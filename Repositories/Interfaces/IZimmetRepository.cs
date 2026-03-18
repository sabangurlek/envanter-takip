using ZimmetTakip.Models;

namespace ZimmetTakip.Repositories.Interfaces
{
    public interface IZimmetRepository : IGenericRepository<Zimmet>
    {
        Task<List<Zimmet>> GetAllWithDetailsAsync();
        Task<Zimmet?> GetByIdWithDetailsAsync(int id);
        Task<List<Zimmet>> GetByKullaniciAsync(int kullaniciId);
        Task<Zimmet?> GetActiveZimmetByUrunAsync(int urunId);
    }
}
