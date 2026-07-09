using System.ComponentModel.DataAnnotations;

namespace MedicalApp.API.DTOs
{
    public class LoginDTO
    {
        [Required(ErrorMessage = "L'email est obligatoire")]
        [EmailAddress(ErrorMessage = "Format d'email invalide")]
        public string Email { get; set; }
        
        [Required(ErrorMessage = "Le mot de passe est obligatoire")]
        [MinLength(6, ErrorMessage = "Le mot de passe doit contenir au moins 6 caractères")]
        public string Password { get; set; }
    }

    public class RegisterDTO
    {
        [Required(ErrorMessage = "L'email est obligatoire")]
        [EmailAddress(ErrorMessage = "Format d'email invalide")]
        public string Email { get; set; }
        
        [Required(ErrorMessage = "Le mot de passe est obligatoire")]
        [MinLength(6, ErrorMessage = "Le mot de passe doit contenir au moins 6 caractères")]
        public string Password { get; set; }
        
        [Required(ErrorMessage = "Le nom est obligatoire")]
        public string Nom { get; set; }
        
        [Required(ErrorMessage = "Le prénom est obligatoire")]
        public string Prenom { get; set; }
        
        [Required(ErrorMessage = "Le rôle est obligatoire")]
        public string Role { get; set; } // "Admin", "Medecin", "Patient"
    }

    public class AuthResponseDTO
    {
        public string Token { get; set; }
        public string Email { get; set; }
        public string Role { get; set; }
        public string Nom { get; set; }
        public string Prenom { get; set; }
        public DateTime Expiration { get; set; }
    }
}
