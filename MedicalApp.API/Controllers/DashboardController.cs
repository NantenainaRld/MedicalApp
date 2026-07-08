using Microsoft.AspNetCore.Mvc;
using MedicalApp.API.Services;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;

namespace MedicalApp.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DashboardController : ControllerBase
    {
        private readonly IDashboardService _dashboardService;
        private readonly ILogger<DashboardController> _logger;

        public DashboardController(IDashboardService dashboardService, ILogger<DashboardController> logger)
        {
            _dashboardService = dashboardService;
            _logger = logger;
        }

        [HttpGet("stats")]
        public async Task<ActionResult> GetStats()
        {
            try
            {
                var stats = await _dashboardService.GetDashboardStatsAsync();
                return Ok(stats);
            }
            catch (System.Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la récupération des statistiques");
                return StatusCode(500, "Une erreur est survenue lors de la récupération des statistiques");
            }
        }

        [HttpGet("daily-trends")]
        public async Task<ActionResult> GetDailyTrends([FromQuery] int days = 30)
        {
            try
            {
                var trends = await _dashboardService.GetDailyTrendsAsync(days);
                return Ok(trends);
            }
            catch (System.Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la récupération des tendances");
                return StatusCode(500, "Une erreur est survenue lors de la récupération des tendances");
            }
        }

        [HttpGet("top-medecins")]
        public async Task<ActionResult> GetTopMedecins([FromQuery] int limit = 5)
        {
            try
            {
                var topMedecins = await _dashboardService.GetTopMedecinsAsync(limit);
                return Ok(topMedecins);
            }
            catch (System.Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la récupération des meilleurs médecins");
                return StatusCode(500, "Une erreur est survenue lors de la récupération des meilleurs médecins");
            }
        }

        [HttpGet("hospitalisations")]
        public async Task<ActionResult> GetHospitalisationsStats()
        {
            try
            {
                var stats = await _dashboardService.GetHospitalisationsStatsAsync();
                return Ok(stats);
            }
            catch (System.Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la récupération des statistiques d'hospitalisation");
                return StatusCode(500, "Une erreur est survenue lors de la récupération des statistiques d'hospitalisation");
            }
        }
    }
}