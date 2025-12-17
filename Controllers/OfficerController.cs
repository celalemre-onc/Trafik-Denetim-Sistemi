using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Proje455_1.Helpers;
using Proje455_1.Models;

namespace Proje455_1.Controllers
{
    [Authorize(Roles = "TrafficOfficer")]
    public class OfficerController : Controller
    {
        private readonly AppDbContext _context;

        public OfficerController(AppDbContext context)
        {
            _context = context;
        }

        // Ana Sayfa: Cezaları Listele
        public IActionResult Index()
        {
            // Cezaları en yeniden en eskiye doğru getir
            var penalties = _context.Penalties
                .Include(p => p.Driver) // Sürücü bilgilerini de getir
                .OrderByDescending(p => p.TransactionDate)
                .ToList();

            // Veritabanında şifreli duran puanları ekranda göstermek için çözüyoruz
            foreach (var item in penalties)
            {
                try
                {
                    string plainScore = EncryptionHelper.DecryptWithDES(item.EncryptedScore);
                    item.DecryptedScore = int.Parse(plainScore);
                }
                catch
                {
                    item.DecryptedScore = 0; // Şifre çözülemezse
                }
            }

            return View(penalties);
        }

        // Yeni Sürücü Ekleme
        [HttpPost]
        public IActionResult AddDriver(string firstName, string lastName, string plate, string tc)
        {
            try
            {
                if (string.IsNullOrEmpty(plate)) throw new Exception("Plaka boş olamaz");

                var driver = new Driver
                {
                    FirstName = firstName,
                    LastName = lastName,
                    LicensePlate = plate.ToUpper(),
                
                };

                _context.Drivers.Add(driver);
                _context.SaveChanges();
                TempData["Success"] = "Sürücü başarıyla eklendi.";
            }
            catch
            {
                TempData["Error"] = "Sürücü eklenirken hata! Plaka daha önce kayıtlı olabilir.";
            }
            return RedirectToAction("Index");
        }
    }
}