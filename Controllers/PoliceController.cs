using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR; // Gerekli
using Proje455_1.Helpers;
using Proje455_1.Hubs; // TrafficHub namespace'i

namespace Proje455_1.Controllers
{
    [Authorize(Roles = "TrafficPolice")]
    public class PoliceController : Controller
    {
        private readonly AppDbContext _context;

        // EKSİK OLAN KISIM BUYDU: Değişkeni burada tanımlıyoruz
        private readonly IHubContext<TrafficHub> _hubContext;

        // Constructor'da (Yapıcı Metot) servisten istiyoruz
        public PoliceController(AppDbContext context, IHubContext<TrafficHub> hubContext)
        {
            _context = context;
            _hubContext = hubContext;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        // EKSİK OLAN KISIM: 'async Task<IActionResult>' yaptık
        public async Task<IActionResult> SubmitRadar(string plate, int speed)
        {
            if (string.IsNullOrEmpty(plate))
            {
                TempData["Message"] = "Plaka boş olamaz.";
                TempData["Type"] = "warning";
                return RedirectToAction("Index");
            }

            if (speed < 50)
            {
                TempData["Message"] = $"Hız ({speed} km/s) yasal sınırda. Ceza gerekmiyor.";
                TempData["Type"] = "info";
                return RedirectToAction("Index");
            }

            try
            {
                // Client Side Şifreleme
                string rawData = $"{plate.ToUpper()}:{speed}";
                string signature = EncryptionHelper.SignData(rawData);
                string encryptedData = EncryptionHelper.EncryptWithDES(rawData);

                // Server Side İşleme (await ile çağırıyoruz)
                string result = await ServerProcessingHelper.ProcessIncomingPacket(_context, encryptedData, signature, _hubContext);

                if (result == "BAŞARILI")
                {
                    TempData["Message"] = $"BAŞARILI! {plate} plakalı araca işlem yapıldı ve sunucuya iletildi.";
                    TempData["Type"] = "success";
                }
                else
                {
                    TempData["Message"] = result;
                    TempData["Type"] = "danger";
                }
            }
            catch (Exception ex)
            {
                TempData["Message"] = "Hata: " + ex.Message;
                TempData["Type"] = "danger";
            }

            return RedirectToAction("Index");
        }
    }
}