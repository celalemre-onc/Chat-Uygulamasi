using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Proje_455.Data;
using Proje_455.Models;

namespace Proje_455.Controllers
{
    public class AdminController : Controller
    {
        private readonly GuvenlikDbContext _context;

        public AdminController(GuvenlikDbContext context)
        {
            _context = context;
        }
        public IActionResult AdminIndex()
        {

            var rol = HttpContext.Session.GetInt32("Rol");
            if (rol != (int)Rol.Admin)
            {
                return RedirectToAction("Index", "Home");
            }

            var model = new AdminPanelViewModel
            {
                Kullanicilar = _context.Kullanicilar.ToList(),
                Mesajlar = _context.Mesajlar
                    .Include(m => m.Gonderen)
                    .Include(m => m.Alici)
                    .OrderByDescending(m => m.GonderilmeTarihi)
                    .ToList()
            };

            return View(model);
        }
        [HttpPost]
        public IActionResult KullaniciSil(int id)
        {
            var kullanici = _context.Kullanicilar
                .Include(k => k.GonderilenMesajlar)
                .Include(k => k.AlinanMesajlar)
                .FirstOrDefault(k => k.Id == id);

            if (kullanici != null)
            {
                // Önce mesajları sil
                _context.Mesajlar.RemoveRange(kullanici.GonderilenMesajlar);
                _context.Mesajlar.RemoveRange(kullanici.AlinanMesajlar);

                // Sonra kullanıcıyı sil
                _context.Kullanicilar.Remove(kullanici);
                _context.SaveChanges();
            }

            return RedirectToAction("AdminIndex");
        }
    }
}
