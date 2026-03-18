using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ZimmetTakip.Services.Interfaces;
using static ZimmetTakip.DTOs.Urun.UrunDtos;

namespace ZimmetTakip.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class UrunController : ControllerBase
    {
        private readonly IUrunService _urunService;

        public UrunController(IUrunService urunService)
        {
            _urunService = urunService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _urunService.GetAllAsync();
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _urunService.GetByIdAsync(id);
            if (result == null)
                return NotFound(new { message = "Ürün bulunamadı." });
            return Ok(result);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([FromBody] UrunCreateDto dto)
        {
            var result = await _urunService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(int id, [FromBody] UrunUpdateDto dto)
        {
            var result = await _urunService.UpdateAsync(id, dto);
            if (!result)
                return NotFound(new { message = "Ürün bulunamadı." });
            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _urunService.DeleteAsync(id);
            if (!result)
                return NotFound(new { message = "Ürün bulunamadı." });
            return NoContent();
        }
    }
}
