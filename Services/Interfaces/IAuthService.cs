using static ZimmetTakip.DTOs.Auth.AuthDtos;

namespace ZimmetTakip.Services.Interfaces
{
    public interface IAuthService
    {
        Task<LoginResponseDto?> LoginAsync(LoginDto dto);
        Task<bool> SifreDegistirAsync(int kullaniciId, SifreDegistirDto dto);
    }
}
