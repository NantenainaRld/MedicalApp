using System;

namespace MedicalApp.API.DTOs
{
    public class OrdonnanceDTO
    {
        public int Id { get; set; }
        public int PatientId { get; set; }
        public string PatientNom { get; set; }
        public string PatientPrenom { get; set; }
        public int MedecinId { get; set; }
        public string MedecinNom { get; set; }
        public string MedecinPrenom { get; set; }
        public string MedecinSpecialite { get; set; }
        public DateTime Date { get; set; }
        public string Medicaments { get; set; }
        public string Posologie { get; set; }
        public string Duree { get; set; }
        public string Instructions { get; set; }
        public DateTime DateExpiration { get; set; }
        public bool EstValide { get; set; }
    }

    public class OrdonnanceCreateDTO
    {
        public int PatientId { get; set; }
        public int MedecinId { get; set; }
        public string Medicaments { get; set; }
        public string Posologie { get; set; }
        public string Duree { get; set; }
        public string Instructions { get; set; }
    }
}
