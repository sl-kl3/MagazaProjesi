
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Rendering;
using MagazaProjesi.Models;
using MagazaProjesi.Repositories;

namespace MagazaProjesi.Controllers
{
    [Authorize(Roles = "Admin")]
    public class UrunController : Controller
    {
        UrunRepository urunRepository =
            new UrunRepository();

        KategoriRepository kategoriRepository =
            new KategoriRepository();

        // Ürünleri listele
        public IActionResult Index()
        {
            var urunListesi =
                urunRepository.TListAll("Kategori");

            return View(urunListesi);
        }

        // Kategorileri seçim kutusuna yükle
        private void KategorileriYukle(int? seciliKategori = null)
        {
            ViewBag.KategoriListesi = new SelectList(
                kategoriRepository.TListAll(),
                "KategoriId",
                "KategoriAdi",
                seciliKategori);
        }

        // Fotoğrafı kaydet
        private string ResimKaydet(IFormFile Fotograf)
        {
            var uzanti = Path.GetExtension(Fotograf.FileName);

            var dosyaAdi = Guid.NewGuid().ToString() + uzanti;

            var klasor = Path.Combine(
                Directory.GetCurrentDirectory(),
                "wwwroot", "Resimler");

            Directory.CreateDirectory(klasor);

            var dosyaYolu = Path.Combine(klasor, dosyaAdi);

            using (var akis = new FileStream(
                dosyaYolu, FileMode.Create))
            {
                Fotograf.CopyTo(akis);
            }

            return "/Resimler/" + dosyaAdi;
        }

        // Eski fotoğrafı sil
        private void ResimSil(string? resim)
        {
            if (string.IsNullOrEmpty(resim))
            {
                return;
            }

            var dosyaAdi = Path.GetFileName(resim);

            var dosyaYolu = Path.Combine(
                Directory.GetCurrentDirectory(),
                "wwwroot", "Resimler", dosyaAdi);

            if (System.IO.File.Exists(dosyaYolu))
            {
                System.IO.File.Delete(dosyaYolu);
            }
        }

        // Fotoğrafın türünü ve boyutunu kontrol et
        private bool ResimGecerli(IFormFile? Fotograf)
        {
            if (Fotograf == null)
            {
                return true;
            }

            var uzanti = Path.GetExtension(
                Fotograf.FileName).ToLowerInvariant();

            string[] izinVerilenler =
            {
                ".jpg", ".jpeg", ".png", ".bmp"
            };

            return izinVerilenler.Contains(uzanti) &&
                   Fotograf.Length > 0 &&
                   Fotograf.Length <= 5 * 1024 * 1024;
        }

        [HttpGet]
        public IActionResult Ekle()
        {
            KategorileriYukle();

            return View();
        }

        // Yeni ürün ekle
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Ekle(
            Urun yeniUrun, IFormFile? Fotograf)
        {
            ModelState.Remove("Kategori");
            ModelState.Remove("Resim");

            if (!ResimGecerli(Fotograf))
            {
                ModelState.AddModelError("",
                    "Geçerli bir fotoğraf seçiniz. En fazla 5 MB.");
            }

            if (kategoriRepository.TGet(yeniUrun.KategoriId) == null)
            {
                ModelState.AddModelError("KategoriId",
                    "Geçerli bir kategori seçiniz.");
            }

            if (!ModelState.IsValid)
            {
                KategorileriYukle(yeniUrun.KategoriId);

                return View(yeniUrun);
            }

            yeniUrun.Resim = Fotograf != null
                ? ResimKaydet(Fotograf)
                : null;

            urunRepository.TAdd(yeniUrun);

            return RedirectToAction("Index");
        }

        // Ürün sil
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Sil(int id)
        {
            var silinecekUrun = urunRepository.TGet(id);

            if (silinecekUrun == null)
            {
                return NotFound();
            }

            var eskiResim = silinecekUrun.Resim;

            urunRepository.TRemove(silinecekUrun);

            ResimSil(eskiResim);

            return RedirectToAction("Index");
        }

        // Güncellenecek ürünü getir
        [HttpGet]
        public IActionResult IDGetir(int id)
        {
            var bulunanUrun = urunRepository.TGet(id);

            if (bulunanUrun == null)
            {
                return NotFound();
            }

            KategorileriYukle(bulunanUrun.KategoriId);

            return View(bulunanUrun);
        }

        // Ürün bilgilerini güncelle
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Guncelle(
            Urun yeniUrun, IFormFile? Fotograf)
        {
            ModelState.Remove("Kategori");
            ModelState.Remove("Resim");

            var mevcutUrun =
                urunRepository.TGet(yeniUrun.UrunId);

            if (mevcutUrun == null)
            {
                return NotFound();
            }

            if (!ResimGecerli(Fotograf))
            {
                ModelState.AddModelError("",
                    "Geçerli bir fotoğraf seçiniz. En fazla 5 MB.");
            }

            if (kategoriRepository.TGet(yeniUrun.KategoriId) == null)
            {
                ModelState.AddModelError("KategoriId",
                    "Geçerli bir kategori seçiniz.");
            }

            if (!ModelState.IsValid)
            {
                yeniUrun.Resim = mevcutUrun.Resim;

                KategorileriYukle(yeniUrun.KategoriId);

                return View("IDGetir", yeniUrun);
            }

            mevcutUrun.UrunAdi = yeniUrun.UrunAdi;
            mevcutUrun.Fiyat = yeniUrun.Fiyat;
            mevcutUrun.Stok = yeniUrun.Stok;
            mevcutUrun.Aciklama = yeniUrun.Aciklama;
            mevcutUrun.KategoriId = yeniUrun.KategoriId;

            var eskiResim = mevcutUrun.Resim;

            if (Fotograf != null)
            {
                mevcutUrun.Resim = ResimKaydet(Fotograf);
            }

            urunRepository.TUpdate(mevcutUrun);

            if (Fotograf != null)
            {
                ResimSil(eskiResim);
            }

            return RedirectToAction("Index");
        }
    }
}
