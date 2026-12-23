
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using MagazaProjesi.Models;
using MagazaProjesi.Repositories;

namespace MagazaProjesi.Controllers
{
    public class HakkimizdaController : Controller
    {
        HakkimizdaRepository hakkimizdaRepository =
            new HakkimizdaRepository();

        // Müşterilere hakkımızda yazısını göster
        [AllowAnonymous]
        public IActionResult Index()
        {
            var bilgi = hakkimizdaRepository
                .TListAll().FirstOrDefault();

            return View(bilgi);
        }

        // Düzenleme sayfasını aç
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public IActionResult Guncelle()
        {
            var bilgi = hakkimizdaRepository
                .TListAll().FirstOrDefault();

            return View(bilgi ?? new Hakkimizda());
        }

        // Hakkımızda yazısını kaydet
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public IActionResult Guncelle(Hakkimizda yeniBilgiler)
        {
            if (string.IsNullOrWhiteSpace(yeniBilgiler.Aciklama))
            {
                ModelState.AddModelError("Aciklama",
                    "Açıklama boş bırakılamaz.");
            }

            if (!ModelState.IsValid)
            {
                return View(yeniBilgiler);
            }

            var mevcutBilgi = hakkimizdaRepository
                .TListAll().FirstOrDefault();

            if (mevcutBilgi == null)
            {
                yeniBilgiler.HakkimizdaId = 0;

                hakkimizdaRepository.TAdd(yeniBilgiler);
            }
            else
            {
                mevcutBilgi.Aciklama = yeniBilgiler.Aciklama;

                hakkimizdaRepository.TUpdate(mevcutBilgi);
            }

            TempData["Mesaj"] = "Hakkımızda bilgisi kaydedildi.";

            return RedirectToAction("Guncelle");
        }
    }
}
