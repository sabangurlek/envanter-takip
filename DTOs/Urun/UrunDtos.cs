using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ZimmetTakip.Models.Enums;

namespace ZimmetTakip.DTOs.Urun
{
    public class UrunDtos
    {
        public class UrunCreateDto
        {
            [Required(ErrorMessage = "Ürün adı zorunludur.")]
            [MaxLength(100)]
            public string Ad { get; set; } = string.Empty;

            [MaxLength(50)]
            public string? SeriNo { get; set; }

            [MaxLength(50)]
            public string? Barkod { get; set; }

            [MaxLength(100)]
            public string? Marka { get; set; }

            [MaxLength(100)]
            public string? Model { get; set; }

            [Range(0, double.MaxValue, ErrorMessage = "Fiyat 0 veya daha fazla olmalıdır.")]
            [Column(TypeName = "decimal(18,2)")]
            public decimal AlisFiyati { get; set; }

            public DateTime AlisTarihi { get; set; } = DateTime.Now;

            [Required(ErrorMessage = "Kategori zorunludur.")]
            public int KategoriId { get; set; }
        }

        public class UrunUpdateDto
        {
            [Required(ErrorMessage = "Ürün adı zorunludur.")]
            [MaxLength(100)]
            public string Ad { get; set; } = string.Empty;

            [MaxLength(50)]
            public string? SeriNo { get; set; }

            [MaxLength(50)]
            public string? Barkod { get; set; }

            [MaxLength(100)]
            public string? Marka { get; set; }

            [MaxLength(100)]
            public string? Model { get; set; }

            [Range(0, double.MaxValue)]
            [Column(TypeName = "decimal(18,2)")]
            public decimal AlisFiyati { get; set; }

            public DateTime AlisTarihi { get; set; }

            public UrunDurum Durum { get; set; }

            public int KategoriId { get; set; }

            public bool AktifMi { get; set; } = true;
        }

        public class UrunReadDto
        {
            public int Id { get; set; }
            public string Ad { get; set; } = string.Empty;
            public string? SeriNo { get; set; }
            public string? Barkod { get; set; }
            public string? Marka { get; set; }
            public string? Model { get; set; }
            public decimal AlisFiyati { get; set; }
            public string Durum { get; set; } = string.Empty;
            public DateTime AlisTarihi { get; set; }
            public DateTime OlusturmaTarihi { get; set; }
            public bool AktifMi { get; set; }
            public int KategoriId { get; set; }
            public string KategoriAd { get; set; } = string.Empty;
            public string KategoriIkon { get; set; } = string.Empty;
            public string? ZimmetliKisi { get; set; }
        }
    }
}
