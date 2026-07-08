using Microsoft.AspNetCore.Mvc;
using MedicalApp.API.DTOs;
using MedicalApp.API.Services;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MedicalApp.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RendezVousController : ControllerBase
    {
        private readonly IRendezVousService _rendezVousService;
        private readonly ILogger<RendezVousController> _logger;

        public RendezVousController(IRendezVousService rendezVousService, ILogger<RendezVousController> logger)
        {
            _rendezVousService = rendezVousService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<RendezVousDTO>>> GetAllRendezVous()
        {
            try
            {
                var rendezVous = await _rendezVousService.GetAllRendezVousAsync();
                return Ok(rendezVous);
            }
            catch (System.Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la récupération des rendez-vous");
                return StatusCode(500, "Une erreur est survenue lors de la récupération des rendez-vous");
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<RendezVousDTO>> GetRendezVousById(int id)
        {
            try
            {
                var rendezVous = await _rendezVousService.GetRendezVousByIdAsync(id);
                return Ok(rendezVous);
            }
            catch (KeyNotFoundException)
            {
                return NotFound($"Rendez-vous avec ID {id} non trouvé");
            }
            catch (System.Exception ex)
            {
                _logger.LogError(ex, $"Erreur lors de la récupération du rendez-vous {id}");
                return StatusCode(500, $"Une erreur est survenue lors de la récupération du rendez-vous {id}");
            }
        }

        [HttpPost]
        public async Task<ActionResult<RendezVousDTO>> CreateRendezVous([FromBody] RendezVousCreateDTO rendezVousDTO)
        {
            try
            {
                var createdRendezVous = await _rendezVousService.CreateRendezVousAsync(rendezVousDTO);
                return CreatedAtAction(nameof(GetRendezVousById), new { id = createdRendezVous.Id }, createdRendezVous);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (System.Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la création du rendez-vous");
                return StatusCode(500, "Une erreur est survenue lors de la création du rendez-vous");
            }
        }

        [HttpPut("{id}/status")]
        public async Task<ActionResult> UpdateRendezVousStatus(int id, [FromBody] string status)
        {
            try
            {
                await _rendezVousService.UpdateRendezVousStatusAsync(id, status);
                return NoContent();
            }
            catch (KeyNotFoundException)
            {
                return NotFound($"Rendez-vous avec ID {id} non trouvé");
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (System.Exception ex)
            {
                _logger.LogError(ex, $"Erreur lors de la mise à jour du statut du rendez-vous {id}");
                return StatusCode(500, $"Une erreur est survenue lors de la mise à jour du statut");
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> CancelRendezVous(int id)
        {
            try
            {
                await _rendezVousService.CancelRendezVousAsync(id);
                return NoContent();
            }
            catch (KeyNotFoundException)
            {
                return NotFound($"Rendez-vous avec ID {id} non trouvé");
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (System.Exception ex)
            {
                _logger.LogError(ex, $"Erreur lors de l'annulation du rendez-vous {id}");
                return StatusCode(500, $"Une erreur est survenue lors de l'annulation du rendez-vous");
            }
        }

        [HttpGet("medecin/{medecinId}")]
        public async Task<ActionResult<IEnumerable<RendezVousDTO>>> GetRendezVousByMedecin(int medecinId)
        {
            try
            {
                var rendezVous = await _rendezVousService.GetRendezVousByMedecinAsync(medecinId);
                return Ok(rendezVous);
            }
            catch (System.Exception ex)
            {
                _logger.LogError(ex, $"Erreur lors de la récupération des rendez-vous du médecin {medecinId}");
                return StatusCode(500, "Une erreur est survenue lors de la récupération des rendez-vous");
            }
        }

        [HttpGet("patient/{patientId}")]
        public async Task<ActionResult<IEnumerable<RendezVousDTO>>> GetRendezVousByPatient(int patientId)
        {
            try
            {
                var rendezVous = await _rendezVousService.GetRendezVousByPatientAsync(patientId);
                return Ok(rendezVous);
            }
            catch (System.Exception ex)
            {
                _logger.LogError(ex, $"Erreur lors de la récupération des rendez-vous du patient {patientId}");
                return StatusCode(500, "Une erreur est survenue lors de la récupération des rendez-vous");
            }
        }

        [HttpGet("today")]
        public async Task<ActionResult<IEnumerable<RendezVousDTO>>> GetTodayRendezVous()
        {
            try
            {
                var rendezVous = await _rendezVousService.GetTodayRendezVousAsync();
                return Ok(rendezVous);
            }
            catch (System.Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la récupération des rendez-vous du jour");
                return StatusCode(500, "Une erreur est survenue lors de la récupération des rendez-vous du jour");
            }
        }
    }
}