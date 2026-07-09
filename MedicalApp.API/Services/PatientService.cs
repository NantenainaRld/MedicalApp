using AutoMapper;
using Microsoft.EntityFrameworkCore;
using MedicalApp.API.Data;
using MedicalApp.API.DTOs;
using MedicalApp.API.Models;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MedicalApp.API.Services
{
    public class PatientService : IPatientService
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<PatientService> _logger;

        public PatientService(
            ApplicationDbContext context, 
            IMapper mapper,
            ILogger<PatientService> logger)
        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<IEnumerable<PatientDTO>> GetAllPatientsAsync()
        {
            try
            {
                var patients = await _context.Patients
                    .Where(p => p.EstActif)
                    .OrderByDescending(p => p.DateCreation)
                    .ToListAsync();
                
                return _mapper.Map<IEnumerable<PatientDTO>>(patients);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la récupération des patients");
                throw new ApplicationException("Erreur serveur lors de la récupération des patients");
            }
        }

        public async Task<PatientDTO> GetPatientByIdAsync(int id)
        {
            try
            {
                var patient = await _context.Patients
                    .Include(p => p.DossierMedical)
                    .FirstOrDefaultAsync(p => p.Id == id && p.EstActif);
                
                if (patient == null)
                {
                    throw new KeyNotFoundException($"Patient avec l'ID {id} non trouvé");
                }
                
                return _mapper.Map<PatientDTO>(patient);
            }
            catch (KeyNotFoundException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erreur lors de la récupération du patient {id}");
                throw new ApplicationException("Erreur serveur lors de la récupération du patient");
            }
        }

        public async Task<PatientDTO> CreatePatientAsync(PatientCreateDTO patientDTO)
        {
            try
            {
                // Validation des champs obligatoires
                if (string.IsNullOrWhiteSpace(patientDTO.Nom))
                    throw new ArgumentException("Le nom est obligatoire");
                
                if (string.IsNullOrWhiteSpace(patientDTO.Prenom))
                    throw new ArgumentException("Le prénom est obligatoire");
                
                if (string.IsNullOrWhiteSpace(patientDTO.Telephone))
                    throw new ArgumentException("Le téléphone est obligatoire");
                
                if (string.IsNullOrWhiteSpace(patientDTO.Email))
                    throw new ArgumentException("L'email est obligatoire");
                
                if (!IsValidEmail(patientDTO.Email))
                    throw new ArgumentException("Format d'email invalide. Exemple: nom@domaine.com");

                if (patientDTO.DateNaissance > DateTime.UtcNow.AddYears(-1))
                    throw new ArgumentException("La date de naissance doit être antérieure à un an");

                // Vérifier si l'email existe déjà
                var existingPatient = await _context.Patients
                    .FirstOrDefaultAsync(p => p.Email == patientDTO.Email && p.EstActif);
                
                if (existingPatient != null)
                {
                    throw new InvalidOperationException($"Un patient avec l'email '{patientDTO.Email}' existe déjà");
                }

                // Vérifier si le téléphone existe déjà
                existingPatient = await _context.Patients
                    .FirstOrDefaultAsync(p => p.Telephone == patientDTO.Telephone && p.EstActif);
                
                if (existingPatient != null)
                {
                    throw new InvalidOperationException($"Un patient avec le téléphone '{patientDTO.Telephone}' existe déjà");
                }

                var patient = _mapper.Map<Patient>(patientDTO);
                patient.DateCreation = DateTime.UtcNow;
                
                await _context.Patients.AddAsync(patient);
                await _context.SaveChangesAsync();

                // Créer automatiquement le dossier médical
                var dossierMedical = new DossierMedical
                {
                    PatientId = patient.Id,
                    AntecedentsMedicaux = "Aucun antécédent connu",
                    TraitementsEnCours = "Aucun traitement en cours",
                    AllergiesConnues = patient.Allergies ?? "Aucune allergie connue",
                    DateCreation = DateTime.UtcNow,
                    EstActif = true
                };
                
                await _context.DossiersMedicaux.AddAsync(dossierMedical);
                await _context.SaveChangesAsync();

                _logger.LogInformation($"Patient créé avec succès : {patient.Nom} {patient.Prenom}");
                
                return _mapper.Map<PatientDTO>(patient);
            }
            catch (ArgumentException ex)
            {
                throw new ApplicationException($"Validation échouée: {ex.Message}");
            }
            catch (InvalidOperationException ex)
            {
                throw new ApplicationException($"Erreur: {ex.Message}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la création du patient");
                throw new ApplicationException("Erreur serveur lors de la création du patient");
            }
        }

        public async Task<PatientDTO> UpdatePatientAsync(int id, PatientDTO patientDTO)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(patientDTO.Nom))
                    throw new ArgumentException("Le nom est obligatoire");
                
                if (string.IsNullOrWhiteSpace(patientDTO.Prenom))
                    throw new ArgumentException("Le prénom est obligatoire");
                
                if (string.IsNullOrWhiteSpace(patientDTO.Telephone))
                    throw new ArgumentException("Le téléphone est obligatoire");
                
                if (string.IsNullOrWhiteSpace(patientDTO.Email))
                    throw new ArgumentException("L'email est obligatoire");
                
                if (!IsValidEmail(patientDTO.Email))
                    throw new ArgumentException("Format d'email invalide. Exemple: nom@domaine.com");

                var patient = await _context.Patients
                    .FirstOrDefaultAsync(p => p.Id == id && p.EstActif);
                
                if (patient == null)
                {
                    throw new KeyNotFoundException($"Patient avec l'ID {id} non trouvé");
                }

                // Vérifier si l'email est déjà utilisé par un autre patient
                if (patient.Email != patientDTO.Email)
                {
                    var existingPatient = await _context.Patients
                        .FirstOrDefaultAsync(p => p.Email == patientDTO.Email && p.Id != id && p.EstActif);
                    
                    if (existingPatient != null)
                    {
                        throw new InvalidOperationException($"L'email '{patientDTO.Email}' est déjà utilisé par un autre patient");
                    }
                }

                _mapper.Map(patientDTO, patient);
                await _context.SaveChangesAsync();
                
                _logger.LogInformation($"Patient mis à jour : {patient.Nom} {patient.Prenom}");
                
                return _mapper.Map<PatientDTO>(patient);
            }
            catch (ArgumentException ex)
            {
                throw new ApplicationException($"Validation échouée: {ex.Message}");
            }
            catch (KeyNotFoundException)
            {
                throw;
            }
            catch (InvalidOperationException ex)
            {
                throw new ApplicationException($"Erreur: {ex.Message}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erreur lors de la mise à jour du patient {id}");
                throw new ApplicationException("Erreur serveur lors de la mise à jour du patient");
            }
        }

        public async Task<bool> DeletePatientAsync(int id)
        {
            try
            {
                var patient = await _context.Patients
                    .FirstOrDefaultAsync(p => p.Id == id && p.EstActif);
                
                if (patient == null)
                {
                    return false;
                }

                patient.EstActif = false;
                await _context.SaveChangesAsync();
                
                _logger.LogInformation($"Patient désactivé : {patient.Nom} {patient.Prenom}");
                
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erreur lors de la suppression du patient {id}");
                throw new ApplicationException("Erreur serveur lors de la suppression du patient");
            }
        }

        public async Task<bool> PatientExistsAsync(int id)
        {
            return await _context.Patients
                .AnyAsync(p => p.Id == id && p.EstActif);
        }

        public async Task<IEnumerable<PatientDTO>> SearchPatientsAsync(string searchTerm)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(searchTerm))
                {
                    return await GetAllPatientsAsync();
                }

                var patients = await _context.Patients
                    .Where(p => p.EstActif && 
                        (p.Nom.Contains(searchTerm) || 
                         p.Prenom.Contains(searchTerm) || 
                         p.Telephone.Contains(searchTerm) ||
                         p.Email.Contains(searchTerm)))
                    .OrderByDescending(p => p.DateCreation)
                    .ToListAsync();
                
                return _mapper.Map<IEnumerable<PatientDTO>>(patients);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erreur lors de la recherche de patients avec le terme : {searchTerm}");
                throw new ApplicationException("Erreur serveur lors de la recherche");
            }
        }

        public async Task<int> GetPatientCountAsync()
        {
            return await _context.Patients
                .CountAsync(p => p.EstActif);
        }

        public async Task<IEnumerable<PatientDTO>> GetActivePatientsAsync()
        {
            return await GetAllPatientsAsync();
        }

        // Méthode utilitaire pour valider l'email
        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }
    }
}
