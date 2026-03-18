using System.ComponentModel.DataAnnotations;

namespace ZimmetTakip.DTOs.Auth
{
    public class AuthDtos
    {
        public class LoginDto
        {
            [Required(ErrorMessage = "Email zorunludur.")]
            [EmailAddress(ErrorMessage = "Geçerli bir email giriniz.")]
            public string Email { get; set; } = string.Empty;

            [Required(ErrorMessage = "Şifre zorunludur.")]
            public string Sifre { get; set; } = string.Empty;
        }

        public class LoginResponseDto
        {
            public string Token { get; set; } = string.Empty;
            public string AdSoyad { get; set; } = string.Empty;
            public string Email { get; set; } = string.Empty;
            public string Rol { get; set; } = string.Empty;
            public int Id { get; set; }
        }

        public class SifreDegistirDto
        {
            [Required(ErrorMessage = "Mevcut şifre zorunludur.")]
            public string MevcutSifre { get; set; } = string.Empty;

            [Required(ErrorMessage = "Yeni şifre zorunludur.")]
            [MinLength(6, ErrorMessage = "Şifre en az 6 karakter olmalıdır.")]
            public string YeniSifre { get; set; } = string.Empty;
        }
    }
}
