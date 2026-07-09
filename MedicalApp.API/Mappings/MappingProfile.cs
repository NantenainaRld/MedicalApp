using AutoMapper;
using MedicalApp.API.DTOs;
using MedicalApp.API.Models;

namespace MedicalApp.API.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Patients
            CreateMap<Patient, PatientDTO>().ReverseMap();
            CreateMap<Patient, PatientCreateDTO>().ReverseMap();
            
            // Médecins - AJOUT
            CreateMap<Medecin, MedecinDTO>().ReverseMap();
            CreateMap<Medecin, MedecinCreateDTO>().ReverseMap();
            
            // Rendez-vous
            CreateMap<RendezVous, RendezVousDTO>()
                .ForMember(dest => dest.PatientNom, opt => opt.MapFrom(src => src.Patient.Nom))
                .ForMember(dest => dest.PatientPrenom, opt => opt.MapFrom(src => src.Patient.Prenom))
                .ForMember(dest => dest.MedecinNom, opt => opt.MapFrom(src => src.Medecin.Nom))
                .ForMember(dest => dest.MedecinPrenom, opt => opt.MapFrom(src => src.Medecin.Prenom))
                .ReverseMap();
            
            CreateMap<RendezVous, RendezVousCreateDTO>().ReverseMap();
            
            // Ordonnances
            CreateMap<Ordonnance, OrdonnanceDTO>()
                .ForMember(dest => dest.PatientNom, opt => opt.MapFrom(src => src.Patient.Nom))
                .ForMember(dest => dest.PatientPrenom, opt => opt.MapFrom(src => src.Patient.Prenom))
                .ForMember(dest => dest.MedecinNom, opt => opt.MapFrom(src => src.Medecin.Nom))
                .ForMember(dest => dest.MedecinPrenom, opt => opt.MapFrom(src => src.Medecin.Prenom))
                .ForMember(dest => dest.MedecinSpecialite, opt => opt.MapFrom(src => src.Medecin.Specialite))
                .ReverseMap();
            
            CreateMap<Ordonnance, OrdonnanceCreateDTO>().ReverseMap();
            
            // Hospitalisations - AJOUT
            CreateMap<Hospitalisation, HospitalisationDTO>()
                .ForMember(dest => dest.PatientNom, opt => opt.MapFrom(src => src.Patient.Nom))
                .ForMember(dest => dest.PatientPrenom, opt => opt.MapFrom(src => src.Patient.Prenom))
                .ForMember(dest => dest.EstSorti, opt => opt.MapFrom(src => src.DateSortie.HasValue))
                .ReverseMap();
            
            CreateMap<Hospitalisation, HospitalisationCreateDTO>().ReverseMap();
        }
    }
}
