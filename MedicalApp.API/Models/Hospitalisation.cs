using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MedicalApp.API.Models
{
    public class Hospitalisation
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        public int PatientId { get; set; }
        
        [ForeignKey("PatientId")]
        public virtual Patient Patient { get; set; }
        
        [Required]
        public DateTime DateEntree { get; set; }
        
        public DateTime? DateSortie { get; set; }
        
        [Required]
        public string Motif { get; set; }
        
        [Required]
        public string Service { get; set; }
        
        public string MedecinTraitant { get; set; }
        
        public string Observations { get; set; }
        
        public DateTime DateCreation { get; set; } = DateTime.UtcNow;
        
        public bool EstActif { get; set; } = true;
        
        public bool EstSorti => DateSortie.HasValue;
    }
}