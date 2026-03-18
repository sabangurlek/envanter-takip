using ZimmetTakip.Models;

namespace ZimmetTakip.Repositories.Interfaces
{
    public interface IUrunRepository : IGenericRepository<Urun>
    {
        Task<List<Urun>> GetAllWithDetailsAsync();
        Task<Urun?> GetByIdWithDetailsAsync(int id);
        Task<List<Urun>> GetByKategoriAsync(int kategoriId);
        Task<bool> SeriNoExistsAsync(string seriNo, int? excludeId = null);
    }
}
