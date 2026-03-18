using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ZimmetTakip.Models.Enums;

namespace ZimmetTakip.Models
{
    public class Kullanici
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string AdSoyad { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string SifreHash { get; set; } = string.Empty;

        public KullaniciRol Rol { get; set; } = KullaniciRol.Personel;

        [MaxLength(100)]
        public string? Departman { get; set; }

        [MaxLength(20)]
        public string? Telefon { get; set; }

        public bool AktifMi { get; set; } = true;

        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

        // Navigation properties
        public ICollection<Zimmet> Zimmetler { get; set; } = new List<Zimmet>();
        public ICollection<Zimmet> VerdigiZimmetler { get; set; } = new List<Zimmet>();
    }
}
