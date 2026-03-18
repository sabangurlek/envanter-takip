using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ZimmetTakip.Services.Interfaces;
using static ZimmetTakip.DTOs.Personel.PersonelDtos;

namespace ZimmetTakip.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class KullaniciController : ControllerBase
    {
        private readonly IKullaniciService _kullaniciService;

        public KullaniciController(IKullaniciService kullaniciService)
        {
            _kullaniciService = kullaniciService;
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAll()
        {
            var result = await _kullaniciService.GetAllAsync();
            return Ok(result);
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _kullaniciService.GetByIdAsync(id);
            if (result == null)
                return NotFound(new { message = "Personel bulunamadı." });
            return Ok(result);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([FromBody] PersonelCreateDto dto)
        {
            var result = await _kullaniciService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(int id, [FromBody] PersonelUpdateDto dto)
        {
            var result = await _kullaniciService.UpdateAsync(id, dto);
            if (!result)
                return NotFound(new { message = "Personel bulunamadı." });
            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _kullaniciService.DeleteAsync(id);
            if (!result)
                return NotFound(new { message = "Personel bulunamadı." });
            return NoContent();
        }
    }
}
