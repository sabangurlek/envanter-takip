using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using ZimmetTakip.Services.Interfaces;
using static ZimmetTakip.DTOs.Zimmet.ZimmetDtos;

namespace ZimmetTakip.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ZimmetController : ControllerBase
    {
        private readonly IZimmetService _zimmetService;

        public ZimmetController(IZimmetService zimmetService)
        {
            _zimmetService = zimmetService;
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAll()
        {
            var result = await _zimmetService.GetAllAsync();
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _zimmetService.GetByIdAsync(id);
            if (result == null)
                return NotFound(new { message = "Zimmet bulunamadı." });
            return Ok(result);
        }

        [HttpGet("personel/{kullaniciId}")]
        public async Task<IActionResult> GetByKullanici(int kullaniciId)
        {
            var result = await _zimmetService.GetByKullaniciAsync(kullaniciId);
            return Ok(result);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([FromBody] ZimmetCreateDto dto)
        {
            var verenId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var result = await _zimmetService.CreateAsync(dto, verenId);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        [HttpPut("{id}/iade")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> IadeAl(int id, [FromBody] ZimmetIadeDto dto)
        {
            var yapanKullanici = User.FindFirst(ClaimTypes.Name)!.Value;
            var result = await _zimmetService.IadeAlAsync(id, dto, yapanKullanici);
            if (!result)
                return NotFound(new { message = "Zimmet bulunamadı." });
            return Ok(new { message = "Zimmet başarıyla iade alındı." });
        }
    }
}
