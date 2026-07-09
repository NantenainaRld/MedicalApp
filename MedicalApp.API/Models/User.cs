using System.ComponentModel.DataAnnotations;

namespace MedicalApp.API.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        
        [Required]
        public string PasswordHash { get; set; }
        
        [Required]
        public string Role { get; set; } // "Admin", "Medecin", "Patient"
        
        public string Nom { get; set; }
        public string Prenom { get; set; }
        public DateTime DateCreation { get; set; } = DateTime.UtcNow;
        public bool EstActif { get; set; } = true;
    }
}
