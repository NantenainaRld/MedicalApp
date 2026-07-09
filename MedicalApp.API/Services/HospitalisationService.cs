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
    public class HospitalisationService : IHospitalisationService
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<HospitalisationService> _logger;

        public HospitalisationService(ApplicationDbContext context, IMapper mapper, ILogger<HospitalisationService> logger)
        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<IEnumerable<HospitalisationDTO>> GetAllAsync()
        {
            try
            {
                var hospitalisations = await _context.Hospitalisations
                    .Include(h => h.Patient)
                    .Where(h => h.EstActif)
                    .OrderByDescending(h => h.DateEntree)
                    .ToListAsync();

                return _mapper.Map<IEnumerable<HospitalisationDTO>>(hospitalisations);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la récupération des hospitalisations");
                throw new ApplicationException("Erreur serveur lors de la récupération des hospitalisations");
            }
        }

        public async Task<HospitalisationDTO> GetByIdAsync(int id)
        {
            try
            {
                var hospitalisation = await _context.Hospitalisations
                    .Include(h => h.Patient)
                    .FirstOrDefaultAsync(h => h.Id == id && h.EstActif);

                if (hospitalisation == null)
                {
                    throw new KeyNotFoundException($"Hospitalisation avec l'ID {id} non trouvée");
                }

                return _mapper.Map<HospitalisationDTO>(hospitalisation);
            }
            catch (KeyNotFoundException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erreur lors de la récupération de l'hospitalisation {id}");
                throw new ApplicationException("Erreur serveur lors de la récupération");
            }
        }

        public async Task<HospitalisationDTO> CreateAsync(HospitalisationCreateDTO dto)
        {
            try
            {
                // Validation
                if (dto.PatientId <= 0)
                    throw new ArgumentException("Le patient est obligatoire");

                if (string.IsNullOrWhiteSpace(dto.Motif))
                    throw new ArgumentException("Le motif est obligatoire");

                if (string.IsNullOrWhiteSpace(dto.Service))
                    throw new ArgumentException("Le service est obligatoire");

                // Vérifier que le patient existe
                var patient = await _context.Patients
                    .FirstOrDefaultAsync(p => p.Id == dto.PatientId && p.EstActif);

                if (patient == null)
                {
                    throw new InvalidOperationException($"Le patient avec l'ID {dto.PatientId} n'existe pas");
                }

                // Vérifier si le patient est déjà hospitalisé
                var existingHospitalisation = await _context.Hospitalisations
                    .FirstOrDefaultAsync(h => h.PatientId == dto.PatientId && !h.DateSortie.HasValue && h.EstActif);

                if (existingHospitalisation != null)
                {
                    throw new InvalidOperationException("Ce patient est déjà hospitalisé");
                }

                var hospitalisation = _mapper.Map<Hospitalisation>(dto);
                hospitalisation.DateCreation = DateTime.UtcNow;
                hospitalisation.EstActif = true;

                await _context.Hospitalisations.AddAsync(hospitalisation);
                await _context.SaveChangesAsync();

                _logger.LogInformation($"Hospitalisation créée pour le patient {patient.Nom} {patient.Prenom}");

                return await GetByIdAsync(hospitalisation.Id);
            }
            catch (ArgumentException)
            {
                throw;
            }
            catch (InvalidOperationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la création de l'hospitalisation");
                throw new ApplicationException("Erreur serveur lors de la création");
            }
        }

        public async Task<HospitalisationDTO> UpdateAsync(HospitalisationDTO dto)
        {
            try
            {
                var hospitalisation = await _context.Hospitalisations
                    .FirstOrDefaultAsync(h => h.Id == dto.Id && h.EstActif);

                if (hospitalisation == null)
                {
                    throw new KeyNotFoundException($"Hospitalisation avec l'ID {dto.Id} non trouvée");
                }

                if (hospitalisation.DateSortie.HasValue)
                {
                    throw new InvalidOperationException("Impossible de modifier une hospitalisation terminée");
                }

                hospitalisation.Motif = dto.Motif;
                hospitalisation.Service = dto.Service;
                hospitalisation.MedecinTraitant = dto.MedecinTraitant;
                hospitalisation.Observations = dto.Observations;

                await _context.SaveChangesAsync();

                _logger.LogInformation($"Hospitalisation {dto.Id} mise à jour");

                return await GetByIdAsync(hospitalisation.Id);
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
                _logger.LogError(ex, $"Erreur lors de la mise à jour de l'hospitalisation {dto.Id}");
                throw new ApplicationException("Erreur serveur lors de la mise à jour");
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            try
            {
                var hospitalisation = await _context.Hospitalisations
                    .FirstOrDefaultAsync(h => h.Id == id && h.EstActif);

                if (hospitalisation == null)
                {
                    return false;
                }

                hospitalisation.EstActif = false;
                await _context.SaveChangesAsync();

                _logger.LogInformation($"Hospitalisation {id} supprimée");

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erreur lors de la suppression de l'hospitalisation {id}");
                throw new ApplicationException("Erreur serveur lors de la suppression");
            }
        }

        public async Task SortirPatientAsync(int id)
        {
            try
            {
                var hospitalisation = await _context.Hospitalisations
                    .FirstOrDefaultAsync(h => h.Id == id && h.EstActif);

                if (hospitalisation == null)
                {
                    throw new KeyNotFoundException($"Hospitalisation avec l'ID {id} non trouvée");
                }

                if (hospitalisation.DateSortie.HasValue)
                {
                    throw new InvalidOperationException("Ce patient est déjà sorti");
                }

                hospitalisation.DateSortie = DateTime.UtcNow;
                await _context.SaveChangesAsync();

                _logger.LogInformation($"Patient sorti de l'hospitalisation {id}");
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
                _logger.LogError(ex, $"Erreur lors de la sortie du patient {id}");
                throw new ApplicationException("Erreur serveur lors de la sortie du patient");
            }
        }

        public async Task<IEnumerable<HospitalisationDTO>> GetByPatientAsync(int patientId)
        {
            try
            {
                var hospitalisations = await _context.Hospitalisations
                    .Include(h => h.Patient)
                    .Where(h => h.PatientId == patientId && h.EstActif)
                    .OrderByDescending(h => h.DateEntree)
                    .ToListAsync();

                return _mapper.Map<IEnumerable<HospitalisationDTO>>(hospitalisations);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erreur lors de la récupération des hospitalisations du patient {patientId}");
                throw new ApplicationException("Erreur serveur lors de la récupération");
            }
        }

        public async Task<IEnumerable<HospitalisationDTO>> GetActivesAsync()
        {
            try
            {
                var hospitalisations = await _context.Hospitalisations
                    .Include(h => h.Patient)
                    .Where(h => !h.DateSortie.HasValue && h.EstActif)
                    .OrderByDescending(h => h.DateEntree)
                    .ToListAsync();

                return _mapper.Map<IEnumerable<HospitalisationDTO>>(hospitalisations);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la récupération des hospitalisations actives");
                throw new ApplicationException("Erreur serveur lors de la récupération");
            }
        }
    }
}
