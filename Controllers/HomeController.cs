using System;
using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using SiparisTakibi.Models;

namespace SiparisTakibi.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly SiparisTakibiDbContext _context;

        public HomeController(ILogger<HomeController> logger, SiparisTakibiDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public IActionResult Index()
        {
            // Veritabanýndan dinamik metrikleri çekiyoruz
            ViewBag.ToplamMusteri = _context.Musteris.Count();
            ViewBag.ToplamUrun = _context.Uruns.Count();
            ViewBag.ToplamSiparis = _context.Siparis.Count();

            // DÜZELTME: SiparisController'da "Beklemede" yazdýðýmýz için durumu buna göre eþitledik.
            // Hem "beklemede" hem "bekliyor" ihtimallerini kapsayacak þekilde kontrol ediyoruz:
            ViewBag.BekleyenIslemler = _context.Siparis
                .Count(s => s.Durumu != null &&
                           (s.Durumu.ToLower().Contains("bekle") || s.Durumu.ToLower().Contains("bekli")));

            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}