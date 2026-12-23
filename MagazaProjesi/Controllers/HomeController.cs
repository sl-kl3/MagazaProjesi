
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using MagazaProjesi.Models;
using MagazaProjesi.Repositories;
using X.PagedList;

namespace MagazaProjesi.Controllers
{
    [AllowAnonymous]
    public class HomeController : Controller
    {
        UrunRepository urunRepository =
            new UrunRepository();

        KategoriRepository kategoriRepository =
            new KategoriRepository();

        // Ürünleri listele ve filtrele
        public IActionResult Index(
            int? kategoriId,
            string? arama,
            int page = 1)
        {
            var urunListesi = urunRepository.TListAll(
                u => (!kategoriId.HasValue ||
                      u.KategoriId == kategoriId) &&
                     (string.IsNullOrWhiteSpace(arama) ||
                      u.UrunAdi.Contains(arama!)),
                "Kategori");

            ViewBag.Kategoriler =
                kategoriRepository.TListAll();

            ViewBag.SeciliKategori = kategoriId;

            ViewBag.Arama = arama;

            var sayfalanmisUrunler = urunListesi
                .OrderBy(u => u.UrunId)
                .ToPagedList(Math.Max(1, page), 8);

            return View(sayfalanmisUrunler);
        }

        // Seçilen ürünün detaylarýný getir
        [HttpGet]
        public IActionResult Detay(int id)
        {
            var bulunanUrun = urunRepository
                .TListAll(u => u.UrunId == id, "Kategori")
                .FirstOrDefault();

            if (bulunanUrun == null)
            {
                return NotFound();
            }

            return View(bulunanUrun);
        }

        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = HttpContext.TraceIdentifier
            });
        }
    }
}
