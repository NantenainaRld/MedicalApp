using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MedicalApp.API.Models
{
    public class RendezVous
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
        public DateTime DateHeure { get; set; }
        
        [Required]
        [StringLength(500)]
        public string Motif { get; set; }
        
        [Required]
        public string Statut { get; set; } = "Planifié";
        
        public string Notes { get; set; }
        
        public DateTime DateCreation { get; set; } = DateTime.UtcNow;
        
        public DateTime? DateAnnulation { get; set; }
        
        public string MotifAnnulation { get; set; }
    }
}