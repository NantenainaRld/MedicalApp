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
    public class MedecinService : IMedecinService
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<MedecinService> _logger;

        public MedecinService(ApplicationDbContext context, IMapper mapper, ILogger<MedecinService> logger)
        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<IEnumerable<MedecinDTO>> GetAllMedecinsAsync()
        {
            try
            {
                var medecins = await _context.Medecins
                    .Where(m => m.EstActif)
                    .OrderBy(m => m.Nom)
                    .ToListAsync();

                return _mapper.Map<IEnumerable<MedecinDTO>>(medecins);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la récupération des médecins");
                throw new ApplicationException("Erreur serveur lors de la récupération des médecins");
            }
        }

        public async Task<MedecinDTO> GetMedecinByIdAsync(int id)
        {
            try
            {
                var medecin = await _context.Medecins
                    .FirstOrDefaultAsync(m => m.Id == id && m.EstActif);

                if (medecin == null)
                {
                    throw new KeyNotFoundException($"Médecin avec l'ID {id} non trouvé");
                }

                return _mapper.Map<MedecinDTO>(medecin);
            }
            catch (KeyNotFoundException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erreur lors de la récupération du médecin {id}");
                throw new ApplicationException("Erreur serveur lors de la récupération");
            }
        }

        public async Task<MedecinDTO> CreateMedecinAsync(MedecinCreateDTO dto)
        {
            try
            {
                // Vérifier si l'email existe déjà
                var existingMedecin = await _context.Medecins
                    .FirstOrDefaultAsync(m => m.Email == dto.Email && m.EstActif);

                if (existingMedecin != null)
                {
                    throw new InvalidOperationException($"Un médecin avec l'email '{dto.Email}' existe déjà");
                }

                var medecin = _mapper.Map<Medecin>(dto);
                medecin.DateCreation = DateTime.UtcNow;
                medecin.EstActif = true;

                await _context.Medecins.AddAsync(medecin);
                await _context.SaveChangesAsync();

                _logger.LogInformation($"Médecin créé : Dr. {medecin.Nom} {medecin.Prenom}");

                return _mapper.Map<MedecinDTO>(medecin);
            }
            catch (InvalidOperationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la création du médecin");
                throw new ApplicationException("Erreur serveur lors de la création");
            }
        }

        public async Task<MedecinDTO> UpdateMedecinAsync(int id, MedecinDTO dto)
        {
            try
            {
                var medecin = await _context.Medecins
                    .FirstOrDefaultAsync(m => m.Id == id && m.EstActif);

                if (medecin == null)
                {
                    throw new KeyNotFoundException($"Médecin avec l'ID {id} non trouvé");
                }

                // Vérifier si l'email est déjà utilisé par un autre médecin
                if (medecin.Email != dto.Email)
                {
                    var existingMedecin = await _context.Medecins
                        .FirstOrDefaultAsync(m => m.Email == dto.Email && m.Id != id && m.EstActif);

                    if (existingMedecin != null)
                    {
                        throw new InvalidOperationException($"L'email '{dto.Email}' est déjà utilisé par un autre médecin");
                    }
                }

                _mapper.Map(dto, medecin);
                await _context.SaveChangesAsync();

                _logger.LogInformation($"Médecin mis à jour : Dr. {medecin.Nom} {medecin.Prenom}");

                return _mapper.Map<MedecinDTO>(medecin);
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
                _logger.LogError(ex, $"Erreur lors de la mise à jour du médecin {id}");
                throw new ApplicationException("Erreur serveur lors de la mise à jour");
            }
        }

        public async Task<bool> DeleteMedecinAsync(int id)
        {
            try
            {
                var medecin = await _context.Medecins
                    .FirstOrDefaultAsync(m => m.Id == id && m.EstActif);

                if (medecin == null)
                {
                    return false;
                }

                medecin.EstActif = false;
                await _context.SaveChangesAsync();

                _logger.LogInformation($"Médecin désactivé : Dr. {medecin.Nom} {medecin.Prenom}");

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erreur lors de la suppression du médecin {id}");
                throw new ApplicationException("Erreur serveur lors de la suppression");
            }
        }

        public async Task<IEnumerable<string>> GetSpecialitesAsync()
        {
            try
            {
                var specialites = await _context.Medecins
                    .Where(m => m.EstActif && !string.IsNullOrWhiteSpace(m.Specialite))
                    .Select(m => m.Specialite)
                    .Distinct()
                    .OrderBy(s => s)
                    .ToListAsync();

                return specialites;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la récupération des spécialités");
                throw new ApplicationException("Erreur serveur lors de la récupération des spécialités");
            }
        }

        public async Task<bool> MedecinExistsAsync(int id)
        {
            return await _context.Medecins.AnyAsync(m => m.Id == id && m.EstActif);
        }
    }
}
