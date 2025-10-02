using Microsoft.AspNetCore.Mvc;
using Proje_455.Data;
using Proje_455.Models;
using System;
using System.Linq;

namespace Proje_455.Controllers
{
    public class AuthController : Controller
    {
        private readonly GuvenlikDbContext _context;

        public AuthController(GuvenlikDbContext context)
        {
            _context = context;
        }

        public IActionResult GirisYap()
        {
            return View();
        }
        [HttpPost]
        public IActionResult GirisYap(string email, string sifre)
        {
            var kullanici = _context.Kullanicilar.FirstOrDefault(k => k.Email == email && k.Sifre == sifre);
            if (kullanici != null)
            {
                HttpContext.Session.SetInt32("KullaniciId", kullanici.Id);
                HttpContext.Session.SetInt32("Rol", (int)kullanici.Rol); // Rol bilgisini de session'a yaz

                // ✅ ROL kontrolü ile yönlendirme
                if (kullanici.Rol == Rol.Admin)
                {
                    return RedirectToAction("AdminIndex", "Admin"); // Admin controller varsa oraya yönlendir
                }

                return RedirectToAction("Index", "Home");
            }

            ViewBag.Hata = "Geçersiz e-posta veya şifre.";
            return View();
        }
        public IActionResult KayitOl()
        {
            return View();
        }

        [HttpPost]
        public IActionResult KayitOl(Kullanici kullanici)
        {
            if (ModelState.IsValid)
            {
                _context.Kullanicilar.Add(kullanici);
                _context.SaveChanges();
                return RedirectToAction("GirisYap");
            }

            return View(kullanici);
        }

        public IActionResult Cikis()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("GirisYap");
        }
    }
}
