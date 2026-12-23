
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using MagazaProjesi.Models;
using MagazaProjesi.Repositories;

namespace MagazaProjesi.Controllers
{
    public class IletisimController : Controller
    {
        IletisimRepository iletisimRepository =
            new IletisimRepository();

        SiteBilgileriRepository siteRepository =
            new SiteBilgileriRepository();

        // Site bilgilerini View'a gönder
        private void SiteBilgileriniYukle()
        {
            ViewBag.SiteBilgileri = siteRepository
                .TListAll().FirstOrDefault();
        }

        // İletişim sayfasını aç
        [HttpGet]
        [AllowAnonymous]
        public IActionResult Index()
        {
            SiteBilgileriniYukle();

            return View();
        }

        // Mesajı kaydet
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public IActionResult Index(Iletisim yeniMesaj)
        {
            if (string.IsNullOrWhiteSpace(yeniMesaj.Ad) ||
                string.IsNullOrWhiteSpace(yeniMesaj.Soyad) ||
                string.IsNullOrWhiteSpace(yeniMesaj.MailAdresi) ||
                string.IsNullOrWhiteSpace(yeniMesaj.Konu) ||
                string.IsNullOrWhiteSpace(yeniMesaj.Mesaj))
            {
                ModelState.AddModelError("",
                    "Lütfen bütün alanları doldurunuz.");
            }

            if (!ModelState.IsValid)
            {
                SiteBilgileriniYukle();

                return View(yeniMesaj);
            }

            yeniMesaj.IletisimId = 0;

            iletisimRepository.TAdd(yeniMesaj);

            TempData["Mesaj"] =
                "Mesajınız başarıyla gönderildi.";

            return RedirectToAction("Index");
        }

        // Gelen mesajları listele
        [Authorize(Roles = "Admin")]
        public IActionResult Mesajlar()
        {
            var mesajListesi =
                iletisimRepository.TListAll();

            return View(mesajListesi);
        }

        // Mesaj sil
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public IActionResult Sil(int id)
        {
            var silinecekMesaj =
                iletisimRepository.TGet(id);

            if (silinecekMesaj == null)
            {
                return NotFound();
            }

            iletisimRepository.TRemove(silinecekMesaj);

            return RedirectToAction("Mesajlar");
        }
    }
}
