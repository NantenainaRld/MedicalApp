using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace MedicalApp.API.Models
{
    public class Patient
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
        public DateTime DateNaissance { get; set; }
        
        [Required]
        public string Genre { get; set; }
        
        [StringLength(200)]
        public string Adresse { get; set; }
        
        [Required]
        [Phone]
        public string Telephone { get; set; }
        
        [EmailAddress]
        public string Email { get; set; }
        
        public string GroupeSanguin { get; set; }
        
        public string Allergies { get; set; }
        
        public DateTime DateCreation { get; set; } = DateTime.UtcNow;
        
        public bool EstActif { get; set; } = true;
        
        // Navigation properties
        [JsonIgnore]
        public virtual DossierMedical DossierMedical { get; set; }
        
        [JsonIgnore]
        public virtual ICollection<RendezVous> RendezVous { get; set; } = new List<RendezVous>();
        
        [JsonIgnore]
        public virtual ICollection<Hospitalisation> Hospitalisations { get; set; } = new List<Hospitalisation>();
        
        [JsonIgnore]
        public virtual ICollection<Ordonnance> Ordonnances { get; set; } = new List<Ordonnance>();
    }
}