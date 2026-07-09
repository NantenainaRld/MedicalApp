using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MedicalApp.API.Models
{
    public class DossierMedical
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        public int PatientId { get; set; }
        
        [ForeignKey("PatientId")]
        public virtual Patient Patient { get; set; }
        
        public string? AntecedentsMedicaux { get; set; }
        
        public string? TraitementsEnCours { get; set; }
        
        public string? AllergiesConnues { get; set; }
        
        public DateTime DateCreation { get; set; } = DateTime.UtcNow;
        
        public DateTime? DateModification { get; set; }
        
        public bool EstActif { get; set; } = true;
    }
}
