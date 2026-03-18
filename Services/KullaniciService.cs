using ZimmetTakip.Models;
using ZimmetTakip.Models.Enums;
using ZimmetTakip.Repositories.Interfaces;
using ZimmetTakip.Services.Interfaces;
using static ZimmetTakip.DTOs.Personel.PersonelDtos;

namespace ZimmetTakip.Services
{
    public class KullaniciService : IKullaniciService
    {
        private readonly IKullaniciRepository _kullaniciRepo;

        public KullaniciService(IKullaniciRepository kullaniciRepo)
        {
            _kullaniciRepo = kullaniciRepo;
        }

        public async Task<List<PersonelReadDto>> GetAllAsync()
        {
            var kullanicilar = await _kullaniciRepo.GetAllWithZimmetCountAsync();
            return kullanicilar.Select(k => MapToReadDto(k)).ToList();
        }

        public async Task<PersonelReadDto?> GetByIdAsync(int id)
        {
            var kullanici = await _kullaniciRepo.GetByIdWithZimmetsAsync(id);
            return kullanici == null ? null : MapToReadDto(kullanici);
        }

        public async Task<PersonelReadDto> CreateAsync(PersonelCreateDto dto)
        {
            var kullanici = new Kullanici
            {
                AdSoyad = dto.AdSoyad,
                Email = dto.Email,
                SifreHash = BCrypt.Net.BCrypt.HashPassword(dto.Sifre),
                Rol = dto.Rol,
                Departman = dto.Departman,
                Telefon = dto.Telefon
            };

            var created = await _kullaniciRepo.CreateAsync(kullanici);
            return MapToReadDto(created);
        }

        public async Task<bool> UpdateAsync(int id, PersonelUpdateDto dto)
        {
            var kullanici = await _kullaniciRepo.GetByIdAsync(id);
            if (kullanici == null) return false;

            kullanici.AdSoyad = dto.AdSoyad;
            kullanici.Email = dto.Email;
            kullanici.Rol = dto.Rol;
            kullanici.Departman = dto.Departman;
            kullanici.Telefon = dto.Telefon;
            kullanici.AktifMi = dto.AktifMi;

            await _kullaniciRepo.UpdateAsync(kullanici);
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var kullanici = await _kullaniciRepo.GetByIdAsync(id);
            if (kullanici == null) return false;

            kullanici.AktifMi = false;
            await _kullaniciRepo.UpdateAsync(kullanici);
            return true;
        }

        private static PersonelReadDto MapToReadDto(Kullanici k) => new()
        {
            Id = k.Id,
            AdSoyad = k.AdSoyad,
            Email = k.Email,
            Rol = k.Rol.ToString(),
            Departman = k.Departman,
            Telefon = k.Telefon,
            AktifMi = k.AktifMi,
            OlusturmaTarihi = k.OlusturmaTarihi,
            AktifZimmetSayisi = k.Zimmetler?.Count(z => z.Durum == ZimmetDurum.Aktif) ?? 0
        };
    }
}
