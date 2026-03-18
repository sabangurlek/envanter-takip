using ZimmetTakip.Models;
using ZimmetTakip.Models.Enums;
using ZimmetTakip.Repositories.Interfaces;
using ZimmetTakip.Services.Interfaces;
using static ZimmetTakip.DTOs.Zimmet.ZimmetDtos;

namespace ZimmetTakip.Services
{
    public class ZimmetService : IZimmetService
    {
        private readonly IZimmetRepository _zimmetRepo;
        private readonly IUrunRepository _urunRepo;

        public ZimmetService(IZimmetRepository zimmetRepo, IUrunRepository urunRepo)
        {
            _zimmetRepo = zimmetRepo;
            _urunRepo = urunRepo;
        }

        public async Task<List<ZimmetReadDto>> GetAllAsync()
        {
            var zimmetler = await _zimmetRepo.GetAllWithDetailsAsync();
            return zimmetler.Select(MapToReadDto).ToList();
        }

        public async Task<List<ZimmetReadDto>> GetByKullaniciAsync(int kullaniciId)
        {
            var zimmetler = await _zimmetRepo.GetByKullaniciAsync(kullaniciId);
            return zimmetler.Select(MapToReadDto).ToList();
        }

        public async Task<ZimmetReadDto?> GetByIdAsync(int id)
        {
            var zimmet = await _zimmetRepo.GetByIdWithDetailsAsync(id);
            return zimmet == null ? null : MapToReadDto(zimmet);
        }

        public async Task<ZimmetReadDto> CreateAsync(ZimmetCreateDto dto, int verenId)
        {
            // Ürün durumunu güncelle
            var urun = await _urunRepo.GetByIdAsync(dto.UrunId);
            if (urun != null)
            {
                urun.Durum = UrunDurum.Zimmetli;
                await _urunRepo.UpdateAsync(urun);
            }

            var zimmet = new Zimmet
            {
                UrunId = dto.UrunId,
                KullaniciId = dto.KullaniciId,
                VerenId = verenId,
                Notlar = dto.Notlar,
                ImzaAlindi = dto.ImzaAlindi,
                Durum = ZimmetDurum.Aktif
            };

            // Geçmiş kaydı ekle
            zimmet.Gecmis.Add(new ZimmetGecmis
            {
                Eylem = "Zimmet verildi",
                Notlar = dto.Notlar,
                YapanKullanici = verenId.ToString()
            });

            var created = await _zimmetRepo.CreateAsync(zimmet);
            var withDetails = await _zimmetRepo.GetByIdWithDetailsAsync(created.Id);
            return MapToReadDto(withDetails!);
        }

        public async Task<bool> IadeAlAsync(int id, ZimmetIadeDto dto, string yapanKullanici)
        {
            var zimmet = await _zimmetRepo.GetByIdAsync(id);
            if (zimmet == null) return false;

            zimmet.Durum = ZimmetDurum.IadeEdildi;
            zimmet.IadeTarihi = DateTime.Now;
            zimmet.Notlar = dto.Notlar;

            // Ürün durumunu güncelle
            var urun = await _urunRepo.GetByIdAsync(zimmet.UrunId);
            if (urun != null)
            {
                urun.Durum = UrunDurum.Depoda;
                await _urunRepo.UpdateAsync(urun);
            }

            await _zimmetRepo.UpdateAsync(zimmet);
            return true;
        }

        private static ZimmetReadDto MapToReadDto(Zimmet z) => new()
        {
            Id = z.Id,
            UrunAd = z.Urun?.Ad ?? "",
            UrunSeriNo = z.Urun?.SeriNo,
            UrunMarka = z.Urun?.Marka,
            KategoriIkon = z.Urun?.Kategori?.Ikon ?? "",
            PersonelAdSoyad = z.Kullanici?.AdSoyad ?? "",
            PersonelDepartman = z.Kullanici?.Departman ?? "",
            VerenAdSoyad = z.Veren?.AdSoyad ?? "",
            ZimmetTarihi = z.ZimmetTarihi,
            IadeTarihi = z.IadeTarihi,
            Durum = z.Durum.ToString(),
            Notlar = z.Notlar,
            ImzaAlindi = z.ImzaAlindi
        };
    }
}
