using ZimmetTakip.Models;
using ZimmetTakip.Models.Enums;
using ZimmetTakip.Repositories.Interfaces;
using ZimmetTakip.Services.Interfaces;
using static ZimmetTakip.DTOs.Urun.UrunDtos;

namespace ZimmetTakip.Services
{
    public class UrunService : IUrunService
    {
        private readonly IUrunRepository _urunRepo;

        public UrunService(IUrunRepository urunRepo)
        {
            _urunRepo = urunRepo;
        }

        public async Task<List<UrunReadDto>> GetAllAsync()
        {
            var urunler = await _urunRepo.GetAllWithDetailsAsync();
            return urunler.Select(u => MapToReadDto(u)).ToList();
        }

        public async Task<UrunReadDto?> GetByIdAsync(int id)
        {
            var urun = await _urunRepo.GetByIdWithDetailsAsync(id);
            return urun == null ? null : MapToReadDto(urun);
        }

        public async Task<UrunReadDto> CreateAsync(UrunCreateDto dto)
        {
            var urun = new Urun
            {
                Ad = dto.Ad,
                SeriNo = dto.SeriNo,
                Barkod = dto.Barkod,
                Marka = dto.Marka,
                Model = dto.Model,
                AlisFiyati = dto.AlisFiyati,
                AlisTarihi = dto.AlisTarihi,
                KategoriId = dto.KategoriId,
                Durum = UrunDurum.Depoda
            };

            var created = await _urunRepo.CreateAsync(urun);
            var withDetails = await _urunRepo.GetByIdWithDetailsAsync(created.Id);
            return MapToReadDto(withDetails!);
        }

        public async Task<bool> UpdateAsync(int id, UrunUpdateDto dto)
        {
            var urun = await _urunRepo.GetByIdAsync(id);
            if (urun == null) return false;

            urun.Ad = dto.Ad;
            urun.SeriNo = dto.SeriNo;
            urun.Barkod = dto.Barkod;
            urun.Marka = dto.Marka;
            urun.Model = dto.Model;
            urun.AlisFiyati = dto.AlisFiyati;
            urun.AlisTarihi = dto.AlisTarihi;
            urun.KategoriId = dto.KategoriId;
            urun.Durum = dto.Durum;
            urun.AktifMi = dto.AktifMi;

            await _urunRepo.UpdateAsync(urun);
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var urun = await _urunRepo.GetByIdAsync(id);
            if (urun == null) return false;

            urun.AktifMi = false; // soft delete
            await _urunRepo.UpdateAsync(urun);
            return true;
        }

        private static UrunReadDto MapToReadDto(Urun u)
        {
            var aktifZimmet = u.Zimmetler?.FirstOrDefault(z => z.Durum == ZimmetDurum.Aktif);
            return new UrunReadDto
            {
                Id = u.Id,
                Ad = u.Ad,
                SeriNo = u.SeriNo,
                Barkod = u.Barkod,
                Marka = u.Marka,
                Model = u.Model,
                AlisFiyati = u.AlisFiyati,
                Durum = u.Durum.ToString(),
                AlisTarihi = u.AlisTarihi,
                OlusturmaTarihi = u.OlusturmaTarihi,
                AktifMi = u.AktifMi,
                KategoriAd = u.Kategori?.Ad ?? "",
                KategoriIkon = u.Kategori?.Ikon ?? "",
                ZimmetliKisi = aktifZimmet?.Kullanici?.AdSoyad
            };
        }
    }
}
