using System.ComponentModel.DataAnnotations;
namespace Proje455_1.Models

{
    public class User
    {
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(50)]
    public string Username { get; set; } = String.Empty;

    [Required]
    public string PasswordHash { get; set; } = String.Empty;

        public UserRole Role { get; set; } 
}
}
