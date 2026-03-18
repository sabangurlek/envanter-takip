using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ZimmetTakip.Models
{
    public class ZimmetGecmis
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public int ZimmetId { get; set; }
        public Zimmet Zimmet { get; set; } = null!;

        [Required]
        [MaxLength(200)]
        public string Eylem { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Notlar { get; set; }

        public DateTime Tarih { get; set; } = DateTime.Now;

        [MaxLength(100)]
        public string YapanKullanici { get; set; } = string.Empty;
    }
}
