using Microsoft.EntityFrameworkCore;
using ZimmetTakip.Data;
using ZimmetTakip.Models;
using ZimmetTakip.Models.Enums;
using ZimmetTakip.Repositories.Interfaces;

namespace ZimmetTakip.Repositories
{
    public class KullaniciRepository : GenericRepository<Kullanici>, IKullaniciRepository
    {
        public KullaniciRepository(AppDbContext context) : base(context) { }

        public async Task<Kullanici?> GetByEmailAsync(string email) =>
            await _context.Kullanicilar
                .FirstOrDefaultAsync(k => k.Email == email && k.AktifMi);

        public async Task<List<Kullanici>> GetAllWithZimmetCountAsync() =>
            await _context.Kullanicilar
                .Include(k => k.Zimmetler.Where(z => z.Durum == ZimmetDurum.Aktif))
                .Where(k => k.AktifMi)
                .OrderBy(k => k.AdSoyad)
                .ToListAsync();

        public async Task<Kullanici?> GetByIdWithZimmetsAsync(int id) =>
            await _context.Kullanicilar
                .Include(k => k.Zimmetler.Where(z => z.Durum == ZimmetDurum.Aktif))
                .ThenInclude(z => z.Urun)
                .ThenInclude(u => u.Kategori)
                .FirstOrDefaultAsync(k => k.Id == id);
    }
}
