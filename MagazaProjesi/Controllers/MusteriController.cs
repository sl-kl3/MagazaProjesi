
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using MagazaProjesi.Repositories;

namespace MagazaProjesi.Controllers
{
    [Authorize(Roles = "Admin")]
    public class MusteriController : Controller
    {
        KullaniciRepository kullaniciRepository =
            new KullaniciRepository();

        // Müşterileri listele
        public IActionResult Index()
        {
            var musteriListesi = kullaniciRepository
                .TListAll(k => k.Rol == "Musteri");

            return View(musteriListesi);
        }
    }
}
