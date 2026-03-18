using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using ZimmetTakip.Services.Interfaces;
using static ZimmetTakip.DTOs.Auth.AuthDtos;

namespace ZimmetTakip.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController: ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            var result = await _authService.LoginAsync(dto);

            if (result == null)
                return Unauthorized(new { message = "Email veya şifre hatalı." });

            return Ok(result);
        }

        [HttpPost("sifre-degistir")]
        [Authorize]
        public async Task<IActionResult> SifreDegistir([FromBody] SifreDegistirDto dto)
        {
            var kullaniciId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var result = await _authService.SifreDegistirAsync(kullaniciId, dto);

            if (!result)
                return BadRequest(new { message = "Mevcut şifre hatalı." });

            return Ok(new { message = "Şifre başarıyla değiştirildi." });
        }

        [HttpGet("me")]
        [Authorize]
        public IActionResult Me()
        {
            return Ok(new
            {
                Id = User.FindFirst(ClaimTypes.NameIdentifier)!.Value,
                AdSoyad = User.FindFirst(ClaimTypes.Name)!.Value,
                Email = User.FindFirst(ClaimTypes.Email)!.Value,
                Rol = User.FindFirst(ClaimTypes.Role)!.Value
            });
        }
    }
}
