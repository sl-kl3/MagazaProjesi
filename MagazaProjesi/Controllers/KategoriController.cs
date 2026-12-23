
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using MagazaProjesi.Models;
using MagazaProjesi.Repositories;

namespace MagazaProjesi.Controllers
{
    [Authorize(Roles = "Admin")]
    public class KategoriController : Controller
    {
        KategoriRepository kategoriRepository =
            new KategoriRepository();

        UrunRepository urunRepository =
            new UrunRepository();

        // Kategorileri listele
        public IActionResult Index()
        {
            var kategoriListesi =
                kategoriRepository.TListAll();

            return View(kategoriListesi);
        }

        [HttpGet]
        public IActionResult Ekle()
        {
            return View();
        }

        // Yeni kategori ekle
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Ekle(Kategori yeniKategori)
        {
            if (!ModelState.IsValid)
            {
                return View(yeniKategori);
            }

            kategoriRepository.TAdd(yeniKategori);

            return RedirectToAction("Index");
        }

        // Kategori sil
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Sil(int id)
        {
            var silinecekKategori =
                kategoriRepository.TGet(id);

            if (silinecekKategori == null)
            {
                return NotFound();
            }

            var urunVarMi = urunRepository
                .TListAll(u => u.KategoriId == id)
                .Any();

            if (urunVarMi)
            {
                TempData["Hata"] =
                    "Bu kategoriye ait ürünler bulunmaktadır.";

                return RedirectToAction("Index");
            }

            kategoriRepository.TRemove(silinecekKategori);

            return RedirectToAction("Index");
        }

        // Güncellenecek kategoriyi getir
        [HttpGet]
        public IActionResult IDGetir(int id)
        {
            var bulunanKategori =
                kategoriRepository.TGet(id);

            if (bulunanKategori == null)
            {
                return NotFound();
            }

            return View(bulunanKategori);
        }

        // Kategori bilgilerini güncelle
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Guncelle(Kategori yeniKategori)
        {
            if (!ModelState.IsValid)
            {
                return View("IDGetir", yeniKategori);
            }

            var mevcutKategori = kategoriRepository
                .TGet(yeniKategori.KategoriId);

            if (mevcutKategori == null)
            {
                return NotFound();
            }

            mevcutKategori.KategoriAdi =
                yeniKategori.KategoriAdi;

            kategoriRepository.TUpdate(mevcutKategori);

            return RedirectToAction("Index");
        }
    }
}
