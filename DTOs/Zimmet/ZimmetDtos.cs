using System.ComponentModel.DataAnnotations;

namespace ZimmetTakip.DTOs.Zimmet
{
    public class ZimmetDtos
    {
        public class ZimmetCreateDto
        {
            [Required(ErrorMessage = "Ürün zorunludur.")]
            public int UrunId { get; set; }

            [Required(ErrorMessage = "Personel zorunludur.")]
            public int KullaniciId { get; set; }

            [MaxLength(500)]
            public string? Notlar { get; set; }

            public bool ImzaAlindi { get; set; } = false;
        }

        public class ZimmetIadeDto
        {
            [MaxLength(500)]
            public string? Notlar { get; set; }
        }

        public class ZimmetReadDto
        {
            public int Id { get; set; }
            public string UrunAd { get; set; } = string.Empty;
            public string? UrunSeriNo { get; set; }
            public string? UrunMarka { get; set; }
            public string KategoriIkon { get; set; } = string.Empty;
            public string PersonelAdSoyad { get; set; } = string.Empty;
            public string PersonelDepartman { get; set; } = string.Empty;
            public string VerenAdSoyad { get; set; } = string.Empty;
            public DateTime ZimmetTarihi { get; set; }
            public DateTime? IadeTarihi { get; set; }
            public string Durum { get; set; } = string.Empty;
            public string? Notlar { get; set; }
            public bool ImzaAlindi { get; set; }
        }

        public class ZimmetGecmisReadDto
        {
            public int Id { get; set; }
            public string Eylem { get; set; } = string.Empty;
            public string? Notlar { get; set; }
            public DateTime Tarih { get; set; }
            public string YapanKullanici { get; set; } = string.Empty;
        }
    }
}
