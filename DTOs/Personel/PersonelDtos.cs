using System.ComponentModel.DataAnnotations;
using ZimmetTakip.Models.Enums;

namespace ZimmetTakip.DTOs.Personel
{
    public class PersonelDtos
    {
        public class PersonelCreateDto
        {
            [Required(ErrorMessage = "Ad Soyad zorunludur.")]
            [MaxLength(100)]
            public string AdSoyad { get; set; } = string.Empty;

            [Required(ErrorMessage = "Email zorunludur.")]
            [EmailAddress(ErrorMessage = "Geçerli bir email giriniz.")]
            public string Email { get; set; } = string.Empty;

            [Required(ErrorMessage = "Şifre zorunludur.")]
            [MinLength(6, ErrorMessage = "Şifre en az 6 karakter olmalıdır.")]
            public string Sifre { get; set; } = string.Empty;

            public KullaniciRol Rol { get; set; } = KullaniciRol.Personel;

            [MaxLength(100)]
            public string? Departman { get; set; }

            [MaxLength(20)]
            public string? Telefon { get; set; }
        }

        public class PersonelUpdateDto
        {
            [Required(ErrorMessage = "Ad Soyad zorunludur.")]
            [MaxLength(100)]
            public string AdSoyad { get; set; } = string.Empty;

            [Required(ErrorMessage = "Email zorunludur.")]
            [EmailAddress]
            public string Email { get; set; } = string.Empty;

            public KullaniciRol Rol { get; set; } = KullaniciRol.Personel;

            [MaxLength(100)]
            public string? Departman { get; set; }

            [MaxLength(20)]
            public string? Telefon { get; set; }

            public bool AktifMi { get; set; } = true;
        }

        public class PersonelReadDto
        {
            public int Id { get; set; }
            public string AdSoyad { get; set; } = string.Empty;
            public string Email { get; set; } = string.Empty;
            public string Rol { get; set; } = string.Empty;
            public string? Departman { get; set; }
            public string? Telefon { get; set; }
            public bool AktifMi { get; set; }
            public DateTime OlusturmaTarihi { get; set; }
            public int AktifZimmetSayisi { get; set; }
        }
    }
}
