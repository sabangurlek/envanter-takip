using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ZimmetTakip.Models.Enums;

namespace ZimmetTakip.Models
{
    public class Urun
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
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

        [Column(TypeName = "decimal(18,2)")]
        public decimal AlisFiyati { get; set; }

        public UrunDurum Durum { get; set; } = UrunDurum.Depoda;

        public DateTime AlisTarihi { get; set; } = DateTime.Now;

        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

        public bool AktifMi { get; set; } = true;

        // Foreign key
        public int KategoriId { get; set; }

        // Navigation properties
        public Kategori Kategori { get; set; } = null!;
        public ICollection<Zimmet> Zimmetler { get; set; } = new List<Zimmet>();
    }
}
