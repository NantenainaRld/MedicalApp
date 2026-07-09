using Microsoft.EntityFrameworkCore;
using MedicalApp.API.Data;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MedicalApp.API.Services
{
    public class DashboardService : IDashboardService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<DashboardService> _logger;

        public DashboardService(ApplicationDbContext context, ILogger<DashboardService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<object> GetDashboardStatsAsync()
        {
            try
            {
                var totalPatients = await _context.Patients.CountAsync(p => p.EstActif);
                var totalMedecins = await _context.Medecins.CountAsync(m => m.EstActif);
                var totalRendezVous = await _context.RendezVous.CountAsync();
                var totalHospitalisations = await _context.Hospitalisations.CountAsync(h => h.EstActif);
                
                var today = DateTime.UtcNow.Date;
                var rendezVousToday = await _context.RendezVous
                    .CountAsync(r => r.DateHeure.Date == today && r.Statut != "Annulé");

                var rendezVousByStatus = await _context.RendezVous
                    .GroupBy(r => r.Statut)
                    .Select(g => new { name = g.Key, value = g.Count() })
                    .ToListAsync();

                var dailyTrends = await _context.RendezVous
                    .Where(r => r.DateHeure >= DateTime.UtcNow.AddDays(-30))
                    .GroupBy(r => r.DateHeure.Date)
                    .Select(g => new { date = g.Key, count = g.Count() })
                    .OrderBy(g => g.date)
                    .ToListAsync();

                return new
                {
                    totalPatients,
                    totalMedecins,
                    totalRendezVous,
                    totalHospitalisations,
                    rendezVousToday,
                    rendezVousByStatus,
                    dailyTrends
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la récupération des statistiques");
                throw new ApplicationException("Impossible de récupérer les statistiques");
            }
        }

        public async Task<IEnumerable<object>> GetDailyTrendsAsync(int days)
        {
            try
            {
                var startDate = DateTime.UtcNow.AddDays(-days);
                var trends = await _context.RendezVous
                    .Where(r => r.DateHeure >= startDate)
                    .GroupBy(r => r.DateHeure.Date)
                    .Select(g => new { date = g.Key, count = g.Count() })
                    .OrderBy(g => g.date)
                    .ToListAsync();

                return trends;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la récupération des tendances");
                throw new ApplicationException("Impossible de récupérer les tendances");
            }
        }

        public async Task<IEnumerable<object>> GetTopMedecinsAsync(int limit)
        {
            try
            {
                var topMedecins = await _context.RendezVous
                    .Where(r => r.Statut != "Annulé")
                    .GroupBy(r => new { r.MedecinId, r.Medecin.Nom, r.Medecin.Prenom })
                    .Select(g => new
                    {
                        medecinId = g.Key.MedecinId,
                        nom = g.Key.Nom,
                        prenom = g.Key.Prenom,
                        nombreRendezVous = g.Count()
                    })
                    .OrderByDescending(g => g.nombreRendezVous)
                    .Take(limit)
                    .ToListAsync();

                return topMedecins;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la récupération des meilleurs médecins");
                throw new ApplicationException("Impossible de récupérer les meilleurs médecins");
            }
        }

        public async Task<object> GetHospitalisationsStatsAsync()
        {
            try
            {
                var total = await _context.Hospitalisations.CountAsync(h => h.EstActif);
                var actives = await _context.Hospitalisations.CountAsync(h => h.EstActif && !h.DateSortie.HasValue);
                var terminees = await _context.Hospitalisations.CountAsync(h => h.DateSortie.HasValue);

                var parService = await _context.Hospitalisations
                    .Where(h => h.EstActif)
                    .GroupBy(h => h.Service)
                    .Select(g => new { service = g.Key, count = g.Count() })
                    .ToListAsync();

                return new
                {
                    total,
                    actives,
                    terminees,
                    parService
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la récupération des statistiques d'hospitalisation");
                throw new ApplicationException("Impossible de récupérer les statistiques d'hospitalisation");
            }
        }
    }
}
