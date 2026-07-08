using System.ComponentModel.DataAnnotations;

namespace MedicalApp.API.DTOs
{
    public class PatientDTO
    {
        public int Id { get; set; }
        
        [Required(ErrorMessage = "Le nom est obligatoire")]
        [StringLength(50, ErrorMessage = "Le nom ne doit pas dépasser 50 caractères")]
        public string Nom { get; set; }
        
        [Required(ErrorMessage = "Le prénom est obligatoire")]
        [StringLength(50, ErrorMessage = "Le prénom ne doit pas dépasser 50 caractères")]
        public string Prenom { get; set; }
        
        [Required(ErrorMessage = "La date de naissance est obligatoire")]
        public DateTime DateNaissance { get; set; }
        
        [Required(ErrorMessage = "Le genre est obligatoire")]
        public string Genre { get; set; }
        
        public string Adresse { get; set; }
        
        [Required(ErrorMessage = "Le téléphone est obligatoire")]
        [Phone(ErrorMessage = "Format de téléphone invalide")]
        public string Telephone { get; set; }
        
        [EmailAddress(ErrorMessage = "Format d'email invalide")]
        public string Email { get; set; }
        
        public string GroupeSanguin { get; set; }
        public string Allergies { get; set; }
        public bool EstActif { get; set; }
    }

    public class PatientCreateDTO
    {
        [Required(ErrorMessage = "Le nom est obligatoire")]
        public string Nom { get; set; }
        
        [Required(ErrorMessage = "Le prénom est obligatoire")]
        public string Prenom { get; set; }
        
        [Required(ErrorMessage = "La date de naissance est obligatoire")]
        public DateTime DateNaissance { get; set; }
        
        [Required(ErrorMessage = "Le genre est obligatoire")]
        public string Genre { get; set; }
        
        public string Adresse { get; set; }
        
        [Required(ErrorMessage = "Le téléphone est obligatoire")]
        public string Telephone { get; set; }
        
        [EmailAddress(ErrorMessage = "Format d'email invalide")]
        public string Email { get; set; }
        
        public string GroupeSanguin { get; set; }
        public string Allergies { get; set; }
    }
}