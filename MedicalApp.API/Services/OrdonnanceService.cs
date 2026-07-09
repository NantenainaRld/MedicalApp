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
    public class OrdonnanceService : IOrdonnanceService
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<OrdonnanceService> _logger;

        public OrdonnanceService(
            ApplicationDbContext context,
            IMapper mapper,
            ILogger<OrdonnanceService> logger)
        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<IEnumerable<OrdonnanceDTO>> GetAllOrdonnancesAsync()
        {
            try
            {
                var ordonnances = await _context.Ordonnances
                    .Include(o => o.Patient)
                    .Include(o => o.Medecin)
                    .OrderByDescending(o => o.Date)
                    .ToListAsync();

                return _mapper.Map<IEnumerable<OrdonnanceDTO>>(ordonnances);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la récupération des ordonnances");
                throw new ApplicationException("Erreur serveur lors de la récupération des ordonnances");
            }
        }

        public async Task<OrdonnanceDTO> GetOrdonnanceByIdAsync(int id)
        {
            try
            {
                var ordonnance = await _context.Ordonnances
                    .Include(o => o.Patient)
                    .Include(o => o.Medecin)
                    .FirstOrDefaultAsync(o => o.Id == id);

                if (ordonnance == null)
                {
                    throw new KeyNotFoundException($"Ordonnance avec l'ID {id} non trouvée");
                }

                return _mapper.Map<OrdonnanceDTO>(ordonnance);
            }
            catch (KeyNotFoundException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erreur lors de la récupération de l'ordonnance {id}");
                throw new ApplicationException("Erreur serveur lors de la récupération");
            }
        }

        public async Task<OrdonnanceDTO> CreateOrdonnanceAsync(OrdonnanceCreateDTO ordonnanceDTO)
        {
            try
            {
                // Validation
                if (ordonnanceDTO.PatientId <= 0)
                    throw new ArgumentException("Le patient est obligatoire");

                if (ordonnanceDTO.MedecinId <= 0)
                    throw new ArgumentException("Le médecin est obligatoire");

                if (string.IsNullOrWhiteSpace(ordonnanceDTO.Medicaments))
                    throw new ArgumentException("Les médicaments sont obligatoires");

                if (string.IsNullOrWhiteSpace(ordonnanceDTO.Posologie))
                    throw new ArgumentException("La posologie est obligatoire");

                if (string.IsNullOrWhiteSpace(ordonnanceDTO.Duree))
                    throw new ArgumentException("La durée est obligatoire");

                // Vérifier que le patient existe
                var patient = await _context.Patients
                    .FirstOrDefaultAsync(p => p.Id == ordonnanceDTO.PatientId && p.EstActif);

                if (patient == null)
                {
                    throw new InvalidOperationException($"Le patient avec l'ID {ordonnanceDTO.PatientId} n'existe pas");
                }

                // Vérifier que le médecin existe
                var medecin = await _context.Medecins
                    .FirstOrDefaultAsync(m => m.Id == ordonnanceDTO.MedecinId && m.EstActif);

                if (medecin == null)
                {
                    throw new InvalidOperationException($"Le médecin avec l'ID {ordonnanceDTO.MedecinId} n'existe pas");
                }

                var ordonnance = _mapper.Map<Ordonnance>(ordonnanceDTO);
                ordonnance.Date = DateTime.UtcNow;
                ordonnance.DateExpiration = DateTime.UtcNow.AddYears(1);
                ordonnance.DateCreation = DateTime.UtcNow;

                await _context.Ordonnances.AddAsync(ordonnance);
                await _context.SaveChangesAsync();

                _logger.LogInformation($"Ordonnance créée pour le patient {patient.Nom} {patient.Prenom}");

                return await GetOrdonnanceByIdAsync(ordonnance.Id);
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
                _logger.LogError(ex, "Erreur lors de la création de l'ordonnance");
                throw new ApplicationException("Erreur serveur lors de la création");
            }
        }

        public async Task<OrdonnanceDTO> UpdateOrdonnanceAsync(int id, OrdonnanceDTO ordonnanceDTO)
        {
            try
            {
                var ordonnance = await _context.Ordonnances
                    .FirstOrDefaultAsync(o => o.Id == id);

                if (ordonnance == null)
                {
                    throw new KeyNotFoundException($"Ordonnance avec l'ID {id} non trouvée");
                }

                ordonnance.Medicaments = ordonnanceDTO.Medicaments;
                ordonnance.Posologie = ordonnanceDTO.Posologie;
                ordonnance.Duree = ordonnanceDTO.Duree;
                ordonnance.Instructions = ordonnanceDTO.Instructions;

                await _context.SaveChangesAsync();

                _logger.LogInformation($"Ordonnance {id} mise à jour");

                return await GetOrdonnanceByIdAsync(id);
            }
            catch (KeyNotFoundException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erreur lors de la mise à jour de l'ordonnance {id}");
                throw new ApplicationException("Erreur serveur lors de la mise à jour");
            }
        }

        public async Task<bool> DeleteOrdonnanceAsync(int id)
        {
            try
            {
                var ordonnance = await _context.Ordonnances
                    .FirstOrDefaultAsync(o => o.Id == id);

                if (ordonnance == null)
                {
                    return false;
                }

                _context.Ordonnances.Remove(ordonnance);
                await _context.SaveChangesAsync();

                _logger.LogInformation($"Ordonnance {id} supprimée");

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erreur lors de la suppression de l'ordonnance {id}");
                throw new ApplicationException("Erreur serveur lors de la suppression");
            }
        }

        public async Task<IEnumerable<OrdonnanceDTO>> GetOrdonnancesByPatientAsync(int patientId)
        {
            try
            {
                var ordonnances = await _context.Ordonnances
                    .Include(o => o.Patient)
                    .Include(o => o.Medecin)
                    .Where(o => o.PatientId == patientId)
                    .OrderByDescending(o => o.Date)
                    .ToListAsync();

                return _mapper.Map<IEnumerable<OrdonnanceDTO>>(ordonnances);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erreur lors de la récupération des ordonnances du patient {patientId}");
                throw new ApplicationException("Erreur serveur lors de la récupération");
            }
        }

        public async Task<IEnumerable<OrdonnanceDTO>> GetValidOrdonnancesAsync()
        {
            try
            {
                var ordonnances = await _context.Ordonnances
                    .Include(o => o.Patient)
                    .Include(o => o.Medecin)
                    .Where(o => o.DateExpiration >= DateTime.UtcNow)
                    .OrderByDescending(o => o.Date)
                    .ToListAsync();

                return _mapper.Map<IEnumerable<OrdonnanceDTO>>(ordonnances);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la récupération des ordonnances valides");
                throw new ApplicationException("Erreur serveur lors de la récupération");
            }
        }

        public async Task<IEnumerable<OrdonnanceDTO>> GetExpiredOrdonnancesAsync()
        {
            try
            {
                var ordonnances = await _context.Ordonnances
                    .Include(o => o.Patient)
                    .Include(o => o.Medecin)
                    .Where(o => o.DateExpiration < DateTime.UtcNow)
                    .OrderByDescending(o => o.Date)
                    .ToListAsync();

                return _mapper.Map<IEnumerable<OrdonnanceDTO>>(ordonnances);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la récupération des ordonnances expirées");
                throw new ApplicationException("Erreur serveur lors de la récupération");
            }
        }
    }
}
