using Microsoft.EntityFrameworkCore;
using ZimmetTakip.Data;
using ZimmetTakip.Models;
using ZimmetTakip.Models.Enums;
using ZimmetTakip.Repositories.Interfaces;

namespace ZimmetTakip.Repositories
{
    public class UrunRepository : GenericRepository<Urun> , IUrunRepository
    {
        public UrunRepository(AppDbContext context) : base(context) { }

        public async Task<List<Urun>> GetAllWithDetailsAsync() =>
            await _context.Urunler
                .Include(u => u.Kategori)
                .Include(u => u.Zimmetler.Where(z => z.Durum == ZimmetDurum.Aktif))
                    .ThenInclude(z => z.Kullanici)
                .Where(u => u.AktifMi)
                .OrderByDescending(u => u.OlusturmaTarihi)
                .ToListAsync();

        public async Task<Urun?> GetByIdWithDetailsAsync(int id) =>
            await _context.Urunler
                .Include(u => u.Kategori)
                .Include(u => u.Zimmetler)
                    .ThenInclude(z => z.Kullanici)
                .FirstOrDefaultAsync(u => u.Id == id);

        public async Task<List<Urun>> GetByKategoriAsync(int kategoriId) =>
            await _context.Urunler
                .Include(u => u.Kategori)
                .Where(u => u.KategoriId == kategoriId && u.AktifMi)
                .ToListAsync();

        public async Task<bool> SeriNoExistsAsync(string seriNo, int? excludeId = null) =>
            await _context.Urunler
                .AnyAsync(u => u.SeriNo == seriNo && u.Id != excludeId);

    }
}
