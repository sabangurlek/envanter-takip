using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ZimmetTakip.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class DepartmanController : ControllerBase
    {
        private static readonly List<string> Departmanlar = new()
    {
        "Bilgi İşlem",
        "Muhasebe",
        "İnsan Kaynakları",
        "Satın Alma",
        "Üst Yönetim", 
    };

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(Departmanlar);
        }
    }
}

