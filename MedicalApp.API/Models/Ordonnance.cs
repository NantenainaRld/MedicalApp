using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MedicalApp.API.Models
{
    public class Ordonnance
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        public int PatientId { get; set; }
        
        [ForeignKey("PatientId")]
        public virtual Patient Patient { get; set; }
        
        [Required]
        public int MedecinId { get; set; }
        
        [ForeignKey("MedecinId")]
        public virtual Medecin Medecin { get; set; }
        
        [Required]
        public DateTime Date { get; set; } = DateTime.UtcNow;
        
        [Required]
        public string Medicaments { get; set; }
        
        public string Posologie { get; set; }
        
        public string Duree { get; set; }
        
        public string Instructions { get; set; }
        
        public DateTime DateExpiration { get; set; }
        
        public DateTime DateCreation { get; set; } = DateTime.UtcNow;
        
        public bool EstValide => DateTime.UtcNow <= DateExpiration;
    }
}