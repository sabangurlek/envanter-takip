using ZimmetTakip.Repositories.Interfaces;
using ZimmetTakip.Services.Interfaces;
using static ZimmetTakip.DTOs.Auth.AuthDtos;

namespace ZimmetTakip.Services
{
    public class AuthService : IAuthService
    {
        private readonly IKullaniciRepository _kullaniciRepo;
        private readonly IJwtService _jwtService;

        public AuthService(IKullaniciRepository kullaniciRepo, IJwtService jwtService)
        {
            _kullaniciRepo = kullaniciRepo;
            _jwtService = jwtService;
        }

        public async Task<LoginResponseDto?> LoginAsync(LoginDto dto)
        {
            var kullanici = await _kullaniciRepo.GetByEmailAsync(dto.Email);

            if (kullanici == null)
                return null;

            if (!BCrypt.Net.BCrypt.Verify(dto.Sifre, kullanici.SifreHash))
                return null;

            var token = _jwtService.TokenOlustur(kullanici);

            return new LoginResponseDto
            {
                Token = token,
                AdSoyad = kullanici.AdSoyad,
                Email = kullanici.Email,
                Rol = kullanici.Rol.ToString(),
                Id = kullanici.Id
            };
        }

        public async Task<bool> SifreDegistirAsync(int kullaniciId, SifreDegistirDto dto)
        {
            var kullanici = await _kullaniciRepo.GetByIdAsync(kullaniciId);

            if (kullanici == null)
                return false;

            if (!BCrypt.Net.BCrypt.Verify(dto.MevcutSifre, kullanici.SifreHash))
                return false;

            kullanici.SifreHash = BCrypt.Net.BCrypt.HashPassword(dto.YeniSifre);
            await _kullaniciRepo.UpdateAsync(kullanici);

            return true;
        }
    }
}
