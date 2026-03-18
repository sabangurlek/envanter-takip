using ZimmetTakip.Models;

namespace ZimmetTakip.Repositories.Interfaces
{
    public interface IKullaniciRepository : IGenericRepository<Kullanici>
    {
        Task<Kullanici?> GetByEmailAsync(string email);
        Task<List<Kullanici>> GetAllWithZimmetCountAsync();
        Task<Kullanici?> GetByIdWithZimmetsAsync(int id);
    }
}
