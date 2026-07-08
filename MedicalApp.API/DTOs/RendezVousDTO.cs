using System.ComponentModel.DataAnnotations;

namespace MedicalApp.API.DTOs
{
    public class RendezVousDTO
    {
        public int Id { get; set; }
        public int PatientId { get; set; }
        public string PatientNom { get; set; }
        public string PatientPrenom { get; set; }
        public int MedecinId { get; set; }
        public string MedecinNom { get; set; }
        public string MedecinPrenom { get; set; }
        
        [Required(ErrorMessage = "La date et l'heure sont obligatoires")]
        public DateTime DateHeure { get; set; }
        
        [Required(ErrorMessage = "Le motif est obligatoire")]
        [StringLength(500, ErrorMessage = "Le motif ne doit pas dépasser 500 caractères")]
        public string Motif { get; set; }
        
        public string Statut { get; set; }
        public string Notes { get; set; }
    }

    public class RendezVousCreateDTO
    {
        [Required(ErrorMessage = "Le patient est obligatoire")]
        public int PatientId { get; set; }
        
        [Required(ErrorMessage = "Le médecin est obligatoire")]
        public int MedecinId { get; set; }
        
        [Required(ErrorMessage = "La date et l'heure sont obligatoires")]
        public DateTime DateHeure { get; set; }
        
        [Required(ErrorMessage = "Le motif est obligatoire")]
        public string Motif { get; set; }
        
        public string Notes { get; set; }
    }
}