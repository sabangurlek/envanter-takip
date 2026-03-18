using static ZimmetTakip.DTOs.Zimmet.ZimmetDtos;

namespace ZimmetTakip.Services.Interfaces
{
    public interface IZimmetService
    {
        Task<List<ZimmetReadDto>> GetAllAsync();
        Task<List<ZimmetReadDto>> GetByKullaniciAsync(int kullaniciId);
        Task<ZimmetReadDto?> GetByIdAsync(int id);
        Task<ZimmetReadDto> CreateAsync(ZimmetCreateDto dto, int verenId);
        Task<bool> IadeAlAsync(int id, ZimmetIadeDto dto, string yapanKullanici);
    }
}
