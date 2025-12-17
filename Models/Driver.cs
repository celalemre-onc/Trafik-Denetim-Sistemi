using System.ComponentModel.DataAnnotations;

namespace Proje455_1.Models
{
    public class Driver
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string FirstName { get; set; } = String.Empty;

        [Required]
        [StringLength(50)]
        public string LastName { get; set; } = String.Empty;

        [Required]
        [StringLength(15)]
        public string LicensePlate { get; set; } = String.Empty; // Plaka (Örn: 34ABC123)


        // İlişki: Bir sürücünün birden fazla cezası olabilir
        public virtual ICollection<Penalty> Penalties { get; set; } = new List<Penalty>();
    }
}
