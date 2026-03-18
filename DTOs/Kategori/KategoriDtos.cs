using System.ComponentModel.DataAnnotations;

namespace ZimmetTakip.DTOs.Kategori
{
    public class KategoriDtos
    {
        public class KategoriCreateDto
        {
            [Required(ErrorMessage = "Kategori adı zorunludur.")]
            [MaxLength(50)]
            public string Ad { get; set; } = string.Empty;

            [MaxLength(10)]
            public string Ikon { get; set; } = "📦";
        }

        public class KategoriUpdateDto
        {
            [Required(ErrorMessage = "Kategori adı zorunludur.")]
            [MaxLength(50)]
            public string Ad { get; set; } = string.Empty;

            [MaxLength(10)]
            public string Ikon { get; set; } = "📦";

            public bool AktifMi { get; set; } = true;
        }

        public class KategoriReadDto
        {
            public int Id { get; set; }
            public string Ad { get; set; } = string.Empty;
            public string Ikon { get; set; } = string.Empty;
            public bool AktifMi { get; set; }
            public int UrunSayisi { get; set; }
        }
    }
}
