using static ZimmetTakip.DTOs.Urun.UrunDtos;

namespace ZimmetTakip.Services.Interfaces
{
    public interface IUrunService
    {
        Task<List<UrunReadDto>> GetAllAsync();
        Task<UrunReadDto?> GetByIdAsync(int id);
        Task<UrunReadDto> CreateAsync(UrunCreateDto dto);
        Task<bool> UpdateAsync(int id, UrunUpdateDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
