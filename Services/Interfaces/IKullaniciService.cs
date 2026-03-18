using static ZimmetTakip.DTOs.Personel.PersonelDtos;

namespace ZimmetTakip.Services.Interfaces
{
    public interface IKullaniciService
    {
        Task<List<PersonelReadDto>> GetAllAsync();
        Task<PersonelReadDto?> GetByIdAsync(int id);
        Task<PersonelReadDto> CreateAsync(PersonelCreateDto dto);
        Task<bool> UpdateAsync(int id, PersonelUpdateDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
