using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Proje_455.Models;
using Proje_455.Helpers;
using System.Diagnostics;
using System;
using Proje_455.Data;
using Microsoft.AspNetCore.SignalR;
using Proje_455.Hubs;
using System.Text;

namespace Proje_455.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly GuvenlikDbContext _context;

        public HomeController(ILogger<HomeController> logger, GuvenlikDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public IActionResult Index()
        {
            var kullaniciId = HttpContext.Session.GetInt32("KullaniciId");
            if (kullaniciId == null) return RedirectToAction("GirisYap", "Auth");

            var mesajlar = _context.Mesajlar
                .Include(m => m.Gonderen)
                .Include(m => m.Alici)
                .Where(m => m.GonderenId == kullaniciId || m.AliciId == kullaniciId)
                .ToList();

            var kisiler = mesajlar
                .Select(m => m.GonderenId == kullaniciId ? m.Alici : m.Gonderen)
                .Distinct()
                .ToList();

            return View(kisiler);
        }

        public IActionResult Detay(int id)
        {
            var kullaniciId = HttpContext.Session.GetInt32("KullaniciId");
            if (kullaniciId == null) return RedirectToAction("GirisYap", "Auth");

            // ?? Alici'yý çekiyoruz
            var alici = _context.Kullanicilar.FirstOrDefault(k => k.Id == id);
            if (alici == null) return NotFound();

            var mesajlar = _context.Mesajlar
                .Include(m => m.Gonderen)
                .Include(m => m.Alici)
                .Where(m =>
                    (m.GonderenId == kullaniciId && m.AliciId == id) ||
                    (m.GonderenId == id && m.AliciId == kullaniciId))
                .OrderBy(m => m.GonderilmeTarihi)
                .ToList();

            // ?? Þifre çözme
            foreach (var mesaj in mesajlar)
            {
                try
                {
                    mesaj.Icerik = KriptoHelper.DesCoz(mesaj.Icerik);
                }
                catch
                {
                    mesaj.Icerik = "[Þifre çözülemedi]";
                }
            }

            ViewBag.AliciId = id;
            ViewBag.Alici = alici; // ? Eklendi

            return View(mesajlar);
        }
        [HttpPost]
        public async Task<IActionResult> MesajGonder([FromBody] MesajGirisModel model, [FromServices] IHubContext<ChatHub> hubContext)
        {
            var gonderenId = HttpContext.Session.GetInt32("KullaniciId");
            if (gonderenId == null) return Unauthorized();

            // ?? Þifreleme
            string sifreliIcerik = KriptoHelper.DesSifrele(model.Icerik);

            // ?? Ýmza oluþtur (düz içerik üzerinden!)
            string imza = KriptoHelper.Imzala(model.Icerik);

            var mesaj = new Mesaj
            {
                GonderenId = gonderenId.Value,
                AliciId = model.AliciId,
                Icerik = sifreliIcerik,
                GonderilmeTarihi = DateTime.Now,
                OkunduMu = false,
                Imza = imza // ? buraya yazmayý unutmamalýyýz
            };

            _context.Mesajlar.Add(mesaj);
            await _context.SaveChangesAsync();

            // SignalR yayýný
            string grupAdi = string.Compare(gonderenId.ToString(), model.AliciId.ToString()) < 0
                ? $"{gonderenId}-{model.AliciId}"
                : $"{model.AliciId}-{gonderenId}";

            await hubContext.Clients.Group(grupAdi)
                .SendAsync("YeniMesaj", gonderenId.ToString(), model.Icerik);

            return Ok();
        }


        public IActionResult YeniMesaj()
        {
            var aktifKullaniciId = HttpContext.Session.GetInt32("KullaniciId");
            if (aktifKullaniciId == null) return RedirectToAction("GirisYap", "Auth");

            var digerKullanicilar = _context.Kullanicilar
                .Where(k => k.Id != aktifKullaniciId)
                .ToList();

            return View(digerKullanicilar);
        }

        // Kullanýcý seçildikten sonra doðrudan mesaj sayfasýna gider
        public IActionResult MesajBaslat(int id)
        {
            return RedirectToAction("Detay", new { id = id });
        }

        public IActionResult Privacy() => View();

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error() =>
            View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
