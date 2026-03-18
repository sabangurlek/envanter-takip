using ZimmetTakip.Models;

namespace ZimmetTakip.Services.Interfaces
{
    public interface IJwtService
    {
        string TokenOlustur(Kullanici kullanici);
    }
}
