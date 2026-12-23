
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using MagazaProjesi.Models;

namespace MagazaProjesi.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        DatabaseConnection c = new DatabaseConnection();

        public IActionResult Index()
        {
            // Mağaza istatistiklerini hesapla
            Default istatistikler = new Default();

            istatistikler.UrunSayisi =
                c.Urunler.Count();

            istatistikler.KategoriSayisi =
                c.Kategoriler.Count();

            istatistikler.MusteriSayisi =
                c.Kullanicilar.Count(k => k.Rol == "Musteri");

            istatistikler.ToplamStok =
                c.Urunler.Sum(u => (int?)u.Stok) ?? 0;

            return View(istatistikler);
        }
    }
}
