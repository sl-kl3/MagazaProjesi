
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using MagazaProjesi.Models;
using MagazaProjesi.Repositories;

namespace MagazaProjesi.Controllers
{
    [Authorize(Roles = "Admin")]
    public class SiteBilgileriController : Controller
    {
        SiteBilgileriRepository siteRepository =
            new SiteBilgileriRepository();

        // Mevcut site bilgilerini getir
        [HttpGet]
        public IActionResult Index()
        {
            var bilgiler = siteRepository
                .TListAll().FirstOrDefault();

            return View(bilgiler ?? new SiteBilgileri());
        }

        // Site bilgilerini kaydet
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Guncelle(SiteBilgileri yeniBilgiler)
        {
            if (!ModelState.IsValid)
            {
                return View("Index", yeniBilgiler);
            }

            var mevcutBilgiler = siteRepository
                .TListAll().FirstOrDefault();

            if (mevcutBilgiler == null)
            {
                yeniBilgiler.SiteBilgileriId = 0;

                siteRepository.TAdd(yeniBilgiler);
            }
            else
            {
                mevcutBilgiler.Telefon = yeniBilgiler.Telefon;
                mevcutBilgiler.MailAdresi = yeniBilgiler.MailAdresi;
                mevcutBilgiler.Facebook = yeniBilgiler.Facebook;
                mevcutBilgiler.X = yeniBilgiler.X;
                mevcutBilgiler.Instagram = yeniBilgiler.Instagram;
                mevcutBilgiler.Youtube = yeniBilgiler.Youtube;

                siteRepository.TUpdate(mevcutBilgiler);
            }

            TempData["Mesaj"] = "Site bilgileri kaydedildi.";

            return RedirectToAction("Index");
        }
    }
}
