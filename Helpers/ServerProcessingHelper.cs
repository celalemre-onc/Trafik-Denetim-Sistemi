using Microsoft.AspNetCore.SignalR;

using Proje455_1.Hubs; // TrafficHub'ı görmek için gerekli
using Proje455_1.Models;

namespace Proje455_1.Helpers
{
    public static class ServerProcessingHelper
    {
        // DİKKAT: Dönüş tipi 'string' yerine 'async Task<string>' yapıldı.
        // Ayrıca parametreye 'IHubContext<TrafficHub>' eklendi.
        public static async Task<string> ProcessIncomingPacket(AppDbContext context, string cipherText, string signature, IHubContext<TrafficHub> hubContext)
        {
            try
            {
                // 1. DES Çözme
                string decryptedData = EncryptionHelper.DecryptWithDES(cipherText);

                // 2. RSA Doğrulama
                bool isVerified = EncryptionHelper.VerifyData(decryptedData, signature);
                if (!isVerified) return "HATA: İmza geçersiz! Veri reddedildi.";

                // 3. Veriyi Ayrıştır
                var parts = decryptedData.Split(':');
                string plate = parts[0];
                int speed = int.Parse(parts[1]);

                // 4. Puan Hesapla
                int score = 0;
                if (speed >= 50 && speed < 70) score = 10;
                else if (speed >= 70 && speed < 100) score = 20;
                else if (speed >= 100) score = 50;

                // 5. Sürücüyü Bul
                var driver = context.Drivers.FirstOrDefault(d => d.LicensePlate == plate);
                if (driver == null) return $"HATA: {plate} plakalı araç sistemde bulunamadı.";

                // 6. Kaydet
                var penalty = new Penalty
                {
                    DriverId = driver.Id,
                    Driver = driver, // Required olduğu için
                    RecordedSpeed = speed,
                    EncryptedScore = EncryptionHelper.EncryptWithDES(score.ToString()),
                    TransactionDate = DateTime.Now
                };

                context.Penalties.Add(penalty);

                // Veritabanı işlemini asenkron yapıyoruz
                await context.SaveChangesAsync();

                // --- SİNYAL GÖNDERME KISMI ---
                // Bağlı olan herkese (özellikle Memur ekranına) "ReceiveUpdate" mesajı yolla.
                await hubContext.Clients.All.SendAsync("ReceiveUpdate");

                return "BAŞARILI";
            }
            catch (Exception ex)
            {
                return "SİSTEM HATASI: " + ex.Message;
            }
        }
    }
}