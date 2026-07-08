using AutoMapper;
using Microsoft.EntityFrameworkCore;
using MedicalApp.API.Data;
using MedicalApp.API.DTOs;
using MedicalApp.API.Models;
using Microsoft.Extensions.Logging;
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
                throw new ApplicationException("Impossible de récupérer la liste des patients");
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
                    _logger.LogWarning($"Patient avec ID {id} non trouvé");
                    throw new KeyNotFoundException($"Patient avec ID {id} non trouvé");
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
                throw new ApplicationException($"Impossible de récupérer le patient {id}");
            }
        }

        public async Task<PatientDTO> CreatePatientAsync(PatientCreateDTO patientDTO)
        {
            try
            {
                // Vérifier si le patient existe déjà
                var existingPatient = await _context.Patients
                    .FirstOrDefaultAsync(p => p.Email == patientDTO.Email && p.EstActif);
                
                if (existingPatient != null)
                {
                    throw new InvalidOperationException("Un patient avec cet email existe déjà");
                }

                // Vérifier le téléphone unique
                existingPatient = await _context.Patients
                    .FirstOrDefaultAsync(p => p.Telephone == patientDTO.Telephone && p.EstActif);
                
                if (existingPatient != null)
                {
                    throw new InvalidOperationException("Un patient avec ce téléphone existe déjà");
                }

                var patient = _mapper.Map<Patient>(patientDTO);
                patient.DateCreation = DateTime.UtcNow;
                
                await _context.Patients.AddAsync(patient);
                await _context.SaveChangesAsync();

                // Créer automatiquement le dossier médical
                var dossierMedical = new DossierMedical
                {
                    PatientId = patient.Id,
                    DateCreation = DateTime.UtcNow,
                    EstActif = true
                };
                
                await _context.DossiersMedicaux.AddAsync(dossierMedical);
                await _context.SaveChangesAsync();

                _logger.LogInformation($"Patient créé avec succès : {patient.Nom} {patient.Prenom}");
                
                return _mapper.Map<PatientDTO>(patient);
            }
            catch (InvalidOperationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la création du patient");
                throw new ApplicationException("Impossible de créer le patient");
            }
        }

        public async Task<PatientDTO> UpdatePatientAsync(int id, PatientDTO patientDTO)
        {
            try
            {
                var patient = await _context.Patients
                    .FirstOrDefaultAsync(p => p.Id == id && p.EstActif);
                
                if (patient == null)
                {
                    throw new KeyNotFoundException($"Patient avec ID {id} non trouvé");
                }

                // Vérifier si l'email est déjà utilisé par un autre patient
                if (patient.Email != patientDTO.Email)
                {
                    var existingPatient = await _context.Patients
                        .FirstOrDefaultAsync(p => p.Email == patientDTO.Email && p.Id != id && p.EstActif);
                    
                    if (existingPatient != null)
                    {
                        throw new InvalidOperationException("Cet email est déjà utilisé par un autre patient");
                    }
                }

                _mapper.Map(patientDTO, patient);
                patient.DateCreation = DateTime.UtcNow;
                
                await _context.SaveChangesAsync();
                
                _logger.LogInformation($"Patient mis à jour : {patient.Nom} {patient.Prenom}");
                
                return _mapper.Map<PatientDTO>(patient);
            }
            catch (KeyNotFoundException)
            {
                throw;
            }
            catch (InvalidOperationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erreur lors de la mise à jour du patient {id}");
                throw new ApplicationException($"Impossible de mettre à jour le patient {id}");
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

                // Suppression logique
                patient.EstActif = false;
                await _context.SaveChangesAsync();
                
                _logger.LogInformation($"Patient désactivé : {patient.Nom} {patient.Prenom}");
                
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erreur lors de la suppression du patient {id}");
                throw new ApplicationException($"Impossible de supprimer le patient {id}");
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
                throw new ApplicationException("Impossible d'effectuer la recherche");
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
    }
}