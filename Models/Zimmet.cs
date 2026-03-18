using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ZimmetTakip.Models.Enums;

namespace ZimmetTakip.Models
{
    public class Zimmet
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        // Hangi ürün
        public int UrunId { get; set; }
        public Urun Urun { get; set; } = null!;

        // Kime zimmetlendi
        public int KullaniciId { get; set; }
        public Kullanici Kullanici { get; set; } = null!;

        // Kim verdi
        public int VerenId { get; set; }

        [ForeignKey("VerenId")]
        public Kullanici Veren { get; set; } = null!;

        public ZimmetDurum Durum { get; set; } = ZimmetDurum.Aktif;

        public DateTime ZimmetTarihi { get; set; } = DateTime.Now;

        public DateTime? IadeTarihi { get; set; }

        [MaxLength(500)]
        public string? Notlar { get; set; }

        public bool ImzaAlindi { get; set; } = false;

        // Zimmet geçmişi
        public ICollection<ZimmetGecmis> Gecmis { get; set; } = new List<ZimmetGecmis>();
    }
}
