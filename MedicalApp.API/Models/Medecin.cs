using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace MedicalApp.API.Models
{
    public class Medecin
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        [StringLength(50)]
        public string Nom { get; set; }
        
        [Required]
        [StringLength(50)]
        public string Prenom { get; set; }
        
        [Required]
        public string Specialite { get; set; }
        
        [Required]
        [Phone]
        public string Telephone { get; set; }
        
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        
        public string Disponibilite { get; set; }
        
        public DateTime DateCreation { get; set; } = DateTime.UtcNow;
        
        public bool EstActif { get; set; } = true;
        
        // Navigation properties
        [JsonIgnore]
        public virtual ICollection<RendezVous> RendezVous { get; set; } = new List<RendezVous>();
        
        [JsonIgnore]
        public virtual ICollection<Ordonnance> Ordonnances { get; set; } = new List<Ordonnance>();
    }
}