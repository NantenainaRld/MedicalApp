using System;

namespace MedicalApp.API.DTOs
{
    public class MedecinDTO
    {
        public int Id { get; set; }
        public string Nom { get; set; }
        public string Prenom { get; set; }
        public string Specialite { get; set; }
        public string Telephone { get; set; }
        public string Email { get; set; }
        public string Disponibilite { get; set; }
        public bool EstActif { get; set; }
    }

    public class MedecinCreateDTO
    {
        public string Nom { get; set; }
        public string Prenom { get; set; }
        public string Specialite { get; set; }
        public string Telephone { get; set; }
        public string Email { get; set; }
        public string Disponibilite { get; set; }
    }
}
