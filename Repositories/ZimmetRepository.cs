using Microsoft.EntityFrameworkCore;
using ZimmetTakip.Data;
using ZimmetTakip.Models;
using ZimmetTakip.Models.Enums;
using ZimmetTakip.Repositories.Interfaces;

namespace ZimmetTakip.Repositories
{
    public class ZimmetRepository : GenericRepository<Zimmet>, IZimmetRepository
    {
        public ZimmetRepository(AppDbContext context) : base(context) { }

        public async Task<List<Zimmet>> GetAllWithDetailsAsync() =>
            await _context.Zimmetler
                .Include(z => z.Urun).ThenInclude(u => u.Kategori)
                .Include(z => z.Kullanici)
                .Include(z => z.Veren)
                .OrderByDescending(z => z.ZimmetTarihi)
                .ToListAsync();

        public async Task<Zimmet?> GetByIdWithDetailsAsync(int id) =>
            await _context.Zimmetler
                .Include(z => z.Urun).ThenInclude(u => u.Kategori)
                .Include(z => z.Kullanici)
                .Include(z => z.Veren)
                .Include(z => z.Gecmis)
                .FirstOrDefaultAsync(z => z.Id == id);

        public async Task<List<Zimmet>> GetByKullaniciAsync(int kullaniciId) =>
            await _context.Zimmetler
                .Include(z => z.Urun).ThenInclude(u => u.Kategori)
                .Include(z => z.Veren)
                .Where(z => z.KullaniciId == kullaniciId)
                .OrderByDescending(z => z.ZimmetTarihi)
                .ToListAsync();

        public async Task<Zimmet?> GetActiveZimmetByUrunAsync(int urunId) =>
            await _context.Zimmetler
                .FirstOrDefaultAsync(z => z.UrunId == urunId && z.Durum == ZimmetDurum.Aktif);
    }
}
