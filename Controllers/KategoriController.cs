using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ZimmetTakip.Data;
using ZimmetTakip.Models;
using static ZimmetTakip.DTOs.Kategori.KategoriDtos;

namespace ZimmetTakip.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class KategoriController : ControllerBase
    {
        private readonly AppDbContext _context;

        public KategoriController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var kategoriler = await _context.Kategoriler
                .Include(k => k.Urunler)
                .Where(k => k.AktifMi)
                .Select(k => new KategoriReadDto
                {
                    Id = k.Id,
                    Ad = k.Ad,
                    Ikon = k.Ikon,
                    AktifMi = k.AktifMi,
                    UrunSayisi = k.Urunler.Count(u => u.AktifMi)
                })
                .ToListAsync();

            return Ok(kategoriler);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var kategori = await _context.Kategoriler
                .Include(k => k.Urunler)
                .FirstOrDefaultAsync(k => k.Id == id);

            if (kategori == null)
                return NotFound(new { message = "Kategori bulunamadı." });

            return Ok(new KategoriReadDto
            {
                Id = kategori.Id,
                Ad = kategori.Ad,
                Ikon = kategori.Ikon,
                AktifMi = kategori.AktifMi,
                UrunSayisi = kategori.Urunler.Count(u => u.AktifMi)
            });
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([FromBody] KategoriCreateDto dto)
        {
            var kategori = new Kategori
            {
                Ad = dto.Ad,
                Ikon = dto.Ikon
            };

            _context.Kategoriler.Add(kategori);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = kategori.Id }, kategori);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(int id, [FromBody] KategoriUpdateDto dto)
        {
            var kategori = await _context.Kategoriler.FindAsync(id);
            if (kategori == null)
                return NotFound(new { message = "Kategori bulunamadı." });

            kategori.Ad = dto.Ad;
            kategori.Ikon = dto.Ikon;
            kategori.AktifMi = dto.AktifMi;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var kategori = await _context.Kategoriler.FindAsync(id);
            if (kategori == null)
                return NotFound(new { message = "Kategori bulunamadı." });

            kategori.AktifMi = false;
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
