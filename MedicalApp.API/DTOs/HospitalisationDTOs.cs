using System;

namespace MedicalApp.API.DTOs
{
    public class HospitalisationDTO
    {
        public int Id { get; set; }
        public int PatientId { get; set; }
        public string PatientNom { get; set; }
        public string PatientPrenom { get; set; }
        public DateTime DateEntree { get; set; }
        public DateTime? DateSortie { get; set; }
        public string Motif { get; set; }
        public string Service { get; set; }
        public string MedecinTraitant { get; set; }
        public string Observations { get; set; }
        public bool EstActif { get; set; }
        public bool EstSorti { get; set; }
    }

    public class HospitalisationCreateDTO
    {
        public int PatientId { get; set; }
        public DateTime DateEntree { get; set; }
        public string Motif { get; set; }
        public string Service { get; set; }
        public string MedecinTraitant { get; set; }
        public string Observations { get; set; }
    }
}
