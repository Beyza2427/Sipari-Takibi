using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SiparisTakibi.Models;

namespace SiparisTakibi.Controllers
{
    public class SiparisController : Controller
    {
        private readonly SiparisTakibiDbContext _context;

        public SiparisController(SiparisTakibiDbContext context)
        {
            _context = context;
        }

        // GET: Siparis/Index (Sipariş Listesi)
        public async Task<IActionResult> Index()
        {
            var siparisler = await _context.Siparis
                .Include(s => s.Musteri)
                .Include(s => s.SiparisDetays)
                    .ThenInclude(sd => sd.Urun)
                .ToListAsync();

            return View(siparisler);
        }

        // GET: Siparis/Create
        public IActionResult Create()
        {
            // Müşterileri veritabanından çekip SelectList oluşturuyoruz
            var musteriler = _context.Musteris.ToList();
            ViewBag.Musteriler = new SelectList(musteriler, "MusteriId", "MusteriAdi");

            // Ürünleri veritabanından çekip SelectList oluşturuyoruz
            var urunler = _context.Uruns.ToList();
            ViewBag.Urunler = new SelectList(urunler, "UrunId", "UrunAdi");

            return View();
        }

        // POST: Siparis/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SiparisOlusturViewModel model)
        {
            if (model.Kalemler == null || !model.Kalemler.Any())
            {
                ModelState.AddModelError("", "En az bir ürün eklemelisiniz.");
            }

            if (ModelState.IsValid)
            {
                // 1. Sipariş Ana Kaydı
                // IslemNo için benzersiz bir kod üretiyoruz (ör: SPR-20260726103045-A1B2)
                string benzersizIslemNo = "SPR-" + DateTime.Now.ToString("yyyyMMddHHmmss") + "-" + Guid.NewGuid().ToString().Substring(0, 4).ToUpper();

                var yeniSiparis = new Sipari
                {
                    MusteriId = model.MusteriId,
                    IslemTarih = DateTime.Now,
                    IslemNo = benzersizIslemNo,
                    Durumu = "Beklemede"

                };

                _context.Siparis.Add(yeniSiparis);
                await _context.SaveChangesAsync();

                // 2. Sipariş Detay Kayıtları
                foreach (var kalem in model.Kalemler)
                {
                    var urun = await _context.Uruns.FindAsync(kalem.UrunId);
                    if (urun != null)
                    {
                        var detay = new SiparisDetay
                        {
                            SiparisId = yeniSiparis.SiparisId,
                            UrunId = kalem.UrunId,
                            Miktar = kalem.Adet,
                            Fiyat = urun.Fiyat
                        };
                        _context.SiparisDetays.Add(detay);
                    }
                }

                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            // Validation hatası aldığında listeleri tekrar dolduruyoruz
            ViewBag.Musteriler = new SelectList(_context.Musteris, "MusteriId", "MusteriAdi", model.MusteriId);
            ViewBag.Urunler = new SelectList(_context.Uruns, "UrunId", "UrunAdi");

            return View(model);
        }
    }
}