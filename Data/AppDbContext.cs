using System.Collections.Generic;
using System.Reflection.Emit;
using ZimmetTakip.Models;
using ZimmetTakip.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace ZimmetTakip.Data
{
    public class AppDbContext: DbContext
    {

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Kullanici> Kullanicilar { get; set; }
        public DbSet<Kategori> Kategoriler { get; set; }
        public DbSet<Urun> Urunler { get; set; }
        public DbSet<Zimmet> Zimmetler { get; set; }
        public DbSet<ZimmetGecmis> ZimmetGecmisler { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Zimmet → Kullanici (zimmetlenen kişi)
            modelBuilder.Entity<Zimmet>()
                .HasOne(z => z.Kullanici)
                .WithMany(k => k.Zimmetler)
                .HasForeignKey(z => z.KullaniciId)
                .OnDelete(DeleteBehavior.Restrict);

            // Zimmet → Veren (zimmetleyen kişi)
            modelBuilder.Entity<Zimmet>()
                .HasOne(z => z.Veren)
                .WithMany(k => k.VerdigiZimmetler)
                .HasForeignKey(z => z.VerenId)
                .OnDelete(DeleteBehavior.Restrict);

            // Urun → Zimmet
            modelBuilder.Entity<Zimmet>()
                .HasOne(z => z.Urun)
                .WithMany(u => u.Zimmetler)
                .HasForeignKey(z => z.UrunId)
                .OnDelete(DeleteBehavior.Restrict);

            // ZimmetGecmis → Zimmet
            modelBuilder.Entity<ZimmetGecmis>()
                .HasOne(g => g.Zimmet)
                .WithMany(z => z.Gecmis)
                .HasForeignKey(g => g.ZimmetId)
                .OnDelete(DeleteBehavior.Cascade);

            // Seed Data — başlangıç verileri
            modelBuilder.Entity<Kullanici>().HasData(
     new Kullanici
     {
         Id = 1,
         AdSoyad = "Sistem Yöneticisi",
         Email = "admin@zimmet.com",
         SifreHash = "$2a$11$N9qo8uLOickgx2ZMRZoMyeIjZAgcfl7p92ldGxad68LJZdL17lhWy",
         Rol = KullaniciRol.Admin,
         Departman = "Bilgi İşlem",
         AktifMi = true,
         OlusturmaTarihi = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
     },
     new Kullanici
     {
         Id = 2,
         AdSoyad = "Ahmet Yılmaz",
         Email = "ahmet@zimmet.com",
         SifreHash = "$2a$11$N9qo8uLOickgx2ZMRZoMyeIjZAgcfl7p92ldGxad68LJZdL17lhWy",
         Rol = KullaniciRol.Personel,
         Departman = "Muhasebe",
         AktifMi = true,
         OlusturmaTarihi = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
     },
     new Kullanici
     {
         Id = 3,
         AdSoyad = "Ayşe Kaya",
         Email = "ayse@zimmet.com",
         SifreHash = "$2a$11$N9qo8uLOickgx2ZMRZoMyeIjZAgcfl7p92ldGxad68LJZdL17lhWy",
         Rol = KullaniciRol.Personel,
         Departman = "İnsan Kaynakları",
         AktifMi = true,
         OlusturmaTarihi = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
     }
 );

            modelBuilder.Entity<Kategori>().HasData(
                new Kategori { Id = 1, Ad = "Bilgisayar", Ikon = "💻", AktifMi = true, OlusturmaTarihi = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
                new Kategori { Id = 2, Ad = "Telefon", Ikon = "📱", AktifMi = true, OlusturmaTarihi = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
                new Kategori { Id = 3, Ad = "Monitör", Ikon = "🖥️", AktifMi = true, OlusturmaTarihi = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
                new Kategori { Id = 4, Ad = "Yazıcı", Ikon = "🖨️", AktifMi = true, OlusturmaTarihi = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
                new Kategori { Id = 5, Ad = "Diğer", Ikon = "📦", AktifMi = true, OlusturmaTarihi = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) }
            );

            modelBuilder.Entity<Urun>().HasData(
                new Urun { Id = 1, Ad = "Dell Laptop", SeriNo = "DL-001", Marka = "Dell", Model = "Latitude 5520", AlisFiyati = 25000, KategoriId = 1, Durum = UrunDurum.Zimmetli, AlisTarihi = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc), OlusturmaTarihi = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc), AktifMi = true },
                new Urun { Id = 2, Ad = "iPhone 14", SeriNo = "IP-001", Marka = "Apple", Model = "iPhone 14", AlisFiyati = 35000, KategoriId = 2, Durum = UrunDurum.Zimmetli, AlisTarihi = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc), OlusturmaTarihi = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc), AktifMi = true },
                new Urun { Id = 3, Ad = "Samsung Monitör", SeriNo = "SM-001", Marka = "Samsung", Model = "27 inch 4K", AlisFiyati = 12000, KategoriId = 3, Durum = UrunDurum.Depoda, AlisTarihi = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc), OlusturmaTarihi = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc), AktifMi = true },
                new Urun { Id = 4, Ad = "HP Yazıcı", SeriNo = "HP-001", Marka = "HP", Model = "LaserJet Pro", AlisFiyati = 8000, KategoriId = 4, Durum = UrunDurum.Depoda, AlisTarihi = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc), OlusturmaTarihi = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc), AktifMi = true }
            );

            modelBuilder.Entity<Zimmet>().HasData(
                new Zimmet { Id = 1, UrunId = 1, KullaniciId = 2, VerenId = 1, Durum = ZimmetDurum.Aktif, ZimmetTarihi = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc), Notlar = "Muhasebe departmanı için", ImzaAlindi = true },
                new Zimmet { Id = 2, UrunId = 2, KullaniciId = 3, VerenId = 1, Durum = ZimmetDurum.Aktif, ZimmetTarihi = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc), Notlar = "IK departmanı için", ImzaAlindi = true }
            );
        }
    }
}
