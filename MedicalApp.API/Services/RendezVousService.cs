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
    public class RendezVousService : IRendezVousService
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<RendezVousService> _logger;

        public RendezVousService(
            ApplicationDbContext context,
            IMapper mapper,
            ILogger<RendezVousService> logger)
        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<IEnumerable<RendezVousDTO>> GetAllRendezVousAsync()
        {
            try
            {
                var rendezVous = await _context.RendezVous
                    .Include(r => r.Patient)
                    .Include(r => r.Medecin)
                    .OrderByDescending(r => r.DateHeure)
                    .ToListAsync();

                return _mapper.Map<IEnumerable<RendezVousDTO>>(rendezVous);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la récupération des rendez-vous");
                throw new ApplicationException("Impossible de récupérer la liste des rendez-vous");
            }
        }

        public async Task<RendezVousDTO> GetRendezVousByIdAsync(int id)
        {
            try
            {
                var rendezVous = await _context.RendezVous
                    .Include(r => r.Patient)
                    .Include(r => r.Medecin)
                    .FirstOrDefaultAsync(r => r.Id == id);

                if (rendezVous == null)
                {
                    throw new KeyNotFoundException($"Rendez-vous avec ID {id} non trouvé");
                }

                return _mapper.Map<RendezVousDTO>(rendezVous);
            }
            catch (KeyNotFoundException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erreur lors de la récupération du rendez-vous {id}");
                throw new ApplicationException($"Impossible de récupérer le rendez-vous {id}");
            }
        }

        public async Task<RendezVousDTO> CreateRendezVousAsync(RendezVousCreateDTO rendezVousDTO)
        {
            try
            {
                // Vérifier si le patient existe
                var patient = await _context.Patients
                    .FirstOrDefaultAsync(p => p.Id == rendezVousDTO.PatientId && p.EstActif);
                if (patient == null)
                {
                    throw new InvalidOperationException("Le patient spécifié n'existe pas");
                }

                // Vérifier si le médecin existe
                var medecin = await _context.Medecins
                    .FirstOrDefaultAsync(m => m.Id == rendezVousDTO.MedecinId && m.EstActif);
                if (medecin == null)
                {
                    throw new InvalidOperationException("Le médecin spécifié n'existe pas");
                }

                // Vérifier que la date est dans le futur
                if (rendezVousDTO.DateHeure <= DateTime.UtcNow)
                {
                    throw new InvalidOperationException("Le rendez-vous doit être planifié dans le futur");
                }

                // Vérifier que le rendez-vous est planifié au moins 24h à l'avance
                if ((rendezVousDTO.DateHeure - DateTime.UtcNow).TotalHours < 24)
                {
                    throw new InvalidOperationException("Les rendez-vous doivent être planifiés au moins 24h à l'avance");
                }

                // Vérifier le nombre de rendez-vous du médecin pour ce jour
                var rdvCount = await _context.RendezVous
                    .CountAsync(r => r.MedecinId == rendezVousDTO.MedecinId &&
                                     r.DateHeure.Date == rendezVousDTO.DateHeure.Date &&
                                     r.Statut != "Annulé");

                if (rdvCount >= 10)
                {
                    throw new InvalidOperationException("Ce médecin a déjà atteint le nombre maximal de rendez-vous pour aujourd'hui (10)");
                }

                // Vérifier les conflits de rendez-vous
                var conflict = await _context.RendezVous
                    .AnyAsync(r => r.MedecinId == rendezVousDTO.MedecinId &&
                                   r.DateHeure == rendezVousDTO.DateHeure &&
                                   r.Statut != "Annulé");

                if (conflict)
                {
                    throw new InvalidOperationException("Ce créneau est déjà occupé par un autre rendez-vous");
                }

                var rendezVous = _mapper.Map<RendezVous>(rendezVousDTO);
                rendezVous.Statut = "Planifié";
                rendezVous.DateCreation = DateTime.UtcNow;

                await _context.RendezVous.AddAsync(rendezVous);
                await _context.SaveChangesAsync();

                _logger.LogInformation($"Rendez-vous créé avec succès pour le patient {patient.Nom} {patient.Prenom}");

                return await GetRendezVousByIdAsync(rendezVous.Id);
            }
            catch (InvalidOperationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la création du rendez-vous");
                throw new ApplicationException("Impossible de créer le rendez-vous");
            }
        }

        public async Task UpdateRendezVousStatusAsync(int id, string status)
        {
            try
            {
                var rendezVous = await _context.RendezVous
                    .FirstOrDefaultAsync(r => r.Id == id);

                if (rendezVous == null)
                {
                    throw new KeyNotFoundException($"Rendez-vous avec ID {id} non trouvé");
                }

                if (!new[] { "Planifié", "Confirmé", "Annulé", "Terminé" }.Contains(status))
                {
                    throw new InvalidOperationException("Statut invalide");
                }

                rendezVous.Statut = status;
                if (status == "Annulé")
                {
                    rendezVous.DateAnnulation = DateTime.UtcNow;
                }

                await _context.SaveChangesAsync();
                _logger.LogInformation($"Statut du rendez-vous {id} mis à jour vers {status}");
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
                _logger.LogError(ex, $"Erreur lors de la mise à jour du statut du rendez-vous {id}");
                throw new ApplicationException($"Impossible de mettre à jour le statut du rendez-vous {id}");
            }
        }

        public async Task CancelRendezVousAsync(int id)
        {
            try
            {
                var rendezVous = await _context.RendezVous
                    .FirstOrDefaultAsync(r => r.Id == id);

                if (rendezVous == null)
                {
                    throw new KeyNotFoundException($"Rendez-vous avec ID {id} non trouvé");
                }

                if (rendezVous.Statut == "Annulé")
                {
                    throw new InvalidOperationException("Ce rendez-vous est déjà annulé");
                }

                if (rendezVous.Statut == "Terminé")
                {
                    throw new InvalidOperationException("Impossible d'annuler un rendez-vous terminé");
                }

                rendezVous.Statut = "Annulé";
                rendezVous.DateAnnulation = DateTime.UtcNow;

                await _context.SaveChangesAsync();
                _logger.LogInformation($"Rendez-vous {id} annulé avec succès");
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
                _logger.LogError(ex, $"Erreur lors de l'annulation du rendez-vous {id}");
                throw new ApplicationException($"Impossible d'annuler le rendez-vous {id}");
            }
        }

        public async Task<IEnumerable<RendezVousDTO>> GetRendezVousByMedecinAsync(int medecinId)
        {
            try
            {
                var rendezVous = await _context.RendezVous
                    .Include(r => r.Patient)
                    .Include(r => r.Medecin)
                    .Where(r => r.MedecinId == medecinId)
                    .OrderByDescending(r => r.DateHeure)
                    .ToListAsync();

                return _mapper.Map<IEnumerable<RendezVousDTO>>(rendezVous);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erreur lors de la récupération des rendez-vous du médecin {medecinId}");
                throw new ApplicationException("Impossible de récupérer les rendez-vous du médecin");
            }
        }

        public async Task<IEnumerable<RendezVousDTO>> GetRendezVousByPatientAsync(int patientId)
        {
            try
            {
                var rendezVous = await _context.RendezVous
                    .Include(r => r.Patient)
                    .Include(r => r.Medecin)
                    .Where(r => r.PatientId == patientId)
                    .OrderByDescending(r => r.DateHeure)
                    .ToListAsync();

                return _mapper.Map<IEnumerable<RendezVousDTO>>(rendezVous);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erreur lors de la récupération des rendez-vous du patient {patientId}");
                throw new ApplicationException("Impossible de récupérer les rendez-vous du patient");
            }
        }

        public async Task<IEnumerable<RendezVousDTO>> GetTodayRendezVousAsync()
        {
            try
            {
                var today = DateTime.UtcNow.Date;
                var tomorrow = today.AddDays(1);

                var rendezVous = await _context.RendezVous
                    .Include(r => r.Patient)
                    .Include(r => r.Medecin)
                    .Where(r => r.DateHeure >= today && r.DateHeure < tomorrow)
                    .OrderBy(r => r.DateHeure)
                    .ToListAsync();

                return _mapper.Map<IEnumerable<RendezVousDTO>>(rendezVous);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la récupération des rendez-vous du jour");
                throw new ApplicationException("Impossible de récupérer les rendez-vous du jour");
            }
        }

        public async Task<bool> RendezVousExistsAsync(int id)
        {
            return await _context.RendezVous.AnyAsync(r => r.Id == id);
        }
    }
}
