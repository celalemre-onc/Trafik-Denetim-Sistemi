using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Proje455_1.Models
{
    public class Penalty
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int DriverId { get; set; } // Foreign Key

        // Navigasyon özelliği (EF'in ilişki kurması için)
        [ForeignKey("DriverId")]
        public virtual required Driver Driver { get; set; }

        public int RecordedSpeed { get; set; } // Hız (Örn: 120) - Bunu şifreli istememiş ama tutmak iyidir.

        [Required]
        public string EncryptedScore { get; set; } = String.Empty;  // ÖNEMLİ: DES ile şifrelenmiş puan burada saklanacak.

        // Veritabanına kaydedilmeyen, sadece kod içinde kullanırken şifreyi çözüp göreceğimiz alan
        [NotMapped]
        public int DecryptedScore { get; set; }

        public DateTime TransactionDate { get; set; } = DateTime.Now;
    }
}
