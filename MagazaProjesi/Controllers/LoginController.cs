
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;
using MagazaProjesi.Models;
using MagazaProjesi.Repositories;

namespace MagazaProjesi.Controllers
{
    public class LoginController : Controller
    {
        KullaniciRepository kullaniciRepository =
            new KullaniciRepository();

        // Kayıt sayfasını aç
        [HttpGet]
        [AllowAnonymous]
        public IActionResult KayitOl()
        {
            return View();
        }

        // Yeni kullanıcıyı kaydet
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public IActionResult KayitOl(Kullanici yeniKullanici, string Sifre)
        {
            ModelState.Remove("SifreHash");
            ModelState.Remove("Rol");

            if (string.IsNullOrWhiteSpace(Sifre) || Sifre.Length < 6)
            {
                ModelState.AddModelError("Sifre",
                    "Şifre en az 6 karakter olmalıdır.");
            }

            if (kullaniciRepository
                .TListAll(k => k.Email == yeniKullanici.Email).Any())
            {
                ModelState.AddModelError("Email",
                    "Bu e-posta adresi zaten kayıtlı.");
            }

            if (!ModelState.IsValid)
            {
                return View(yeniKullanici);
            }

            var sifreleyici = new PasswordHasher<Kullanici>();

            yeniKullanici.SifreHash =
                sifreleyici.HashPassword(yeniKullanici, Sifre);

            yeniKullanici.KullaniciId = 0;
            yeniKullanici.Rol = "Musteri";

            kullaniciRepository.TAdd(yeniKullanici);

            TempData["Mesaj"] =
                "Kayıt başarılı. Giriş yapabilirsiniz.";

            return RedirectToAction("GirisYap");
        }

        // Giriş sayfasını aç
        [HttpGet]
        [AllowAnonymous]
        public IActionResult GirisYap()
        {
            return View();
        }

        // Kullanıcı giriş işlemi
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> GirisYap(string Email, string Sifre)
        {
            var girisBilgileri = kullaniciRepository
                .TListAll(k => k.Email == Email)
                .FirstOrDefault();

            if (girisBilgileri != null &&
                !string.IsNullOrWhiteSpace(Sifre))
            {
                var sifreleyici = new PasswordHasher<Kullanici>();

                var sonuc = sifreleyici.VerifyHashedPassword(
                    girisBilgileri,
                    girisBilgileri.SifreHash,
                    Sifre);

                if (sonuc != PasswordVerificationResult.Failed)
                {
                    var claims = new List<Claim>
                    {
                        new Claim(ClaimTypes.Name,
                            girisBilgileri.AdSoyad),

                        new Claim(ClaimTypes.Email,
                            girisBilgileri.Email),

                        new Claim(ClaimTypes.Role,
                            girisBilgileri.Rol)
                    };

                    var identity = new ClaimsIdentity(
                        claims,
                        CookieAuthenticationDefaults.AuthenticationScheme);

                    var principal = new ClaimsPrincipal(identity);

                    await HttpContext.SignInAsync(
                        CookieAuthenticationDefaults.AuthenticationScheme,
                        principal);

                    if (girisBilgileri.Rol == "Admin")
                    {
                        return RedirectToAction("Index", "Admin");
                    }

                    return RedirectToAction("Index", "Home");
                }
            }

            ViewBag.Uyari = "E-posta veya şifre yanlış.";

            return View();
        }

        // Çıkış işlemi
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cikis()
        {
            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme);

            return RedirectToAction("GirisYap");
        }

        // Yetkisiz erişim
        [AllowAnonymous]
        public IActionResult ErisimYok()
        {
            return Content("Bu sayfaya erişim yetkiniz yok.");
        }
    }
}
