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
    public class OrdonnancesController : ControllerBase
    {
        private readonly IOrdonnanceService _ordonnanceService;
        private readonly ILogger<OrdonnancesController> _logger;

        public OrdonnancesController(IOrdonnanceService ordonnanceService, ILogger<OrdonnancesController> logger)
        {
            _ordonnanceService = ordonnanceService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<OrdonnanceDTO>>> GetAll()
        {
            try
            {
                var ordonnances = await _ordonnanceService.GetAllOrdonnancesAsync();
                return Ok(ordonnances);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la récupération des ordonnances");
                return StatusCode(500, new { message = "Erreur serveur lors de la récupération des ordonnances" });
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<OrdonnanceDTO>> GetById(int id)
        {
            try
            {
                var ordonnance = await _ordonnanceService.GetOrdonnanceByIdAsync(id);
                return Ok(ordonnance);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erreur lors de la récupération de l'ordonnance {id}");
                return StatusCode(500, new { message = "Erreur serveur lors de la récupération" });
            }
        }

        [HttpPost]
        public async Task<ActionResult<OrdonnanceDTO>> Create([FromBody] OrdonnanceCreateDTO dto)
        {
            try
            {
                var result = await _ordonnanceService.CreateOrdonnanceAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la création de l'ordonnance");
                return StatusCode(500, new { message = "Erreur serveur lors de la création" });
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<OrdonnanceDTO>> Update(int id, [FromBody] OrdonnanceDTO dto)
        {
            try
            {
                if (id != dto.Id)
                {
                    return BadRequest(new { message = "L'ID de l'URL ne correspond pas à l'ID de l'objet" });
                }

                var result = await _ordonnanceService.UpdateOrdonnanceAsync(id, dto);
                return Ok(result);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erreur lors de la mise à jour de l'ordonnance {id}");
                return StatusCode(500, new { message = "Erreur serveur lors de la mise à jour" });
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            try
            {
                var result = await _ordonnanceService.DeleteOrdonnanceAsync(id);
                if (!result)
                {
                    return NotFound(new { message = $"Ordonnance avec l'ID {id} non trouvée" });
                }
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erreur lors de la suppression de l'ordonnance {id}");
                return StatusCode(500, new { message = "Erreur serveur lors de la suppression" });
            }
        }

        [HttpGet("patient/{patientId}")]
        public async Task<ActionResult<IEnumerable<OrdonnanceDTO>>> GetByPatient(int patientId)
        {
            try
            {
                var ordonnances = await _ordonnanceService.GetOrdonnancesByPatientAsync(patientId);
                return Ok(ordonnances);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erreur lors de la récupération des ordonnances du patient {patientId}");
                return StatusCode(500, new { message = "Erreur serveur lors de la récupération" });
            }
        }

        [HttpGet("valides")]
        public async Task<ActionResult<IEnumerable<OrdonnanceDTO>>> GetValides()
        {
            try
            {
                var ordonnances = await _ordonnanceService.GetValidOrdonnancesAsync();
                return Ok(ordonnances);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la récupération des ordonnances valides");
                return StatusCode(500, new { message = "Erreur serveur lors de la récupération" });
            }
        }

        [HttpGet("expirees")]
        public async Task<ActionResult<IEnumerable<OrdonnanceDTO>>> GetExpirees()
        {
            try
            {
                var ordonnances = await _ordonnanceService.GetExpiredOrdonnancesAsync();
                return Ok(ordonnances);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la récupération des ordonnances expirées");
                return StatusCode(500, new { message = "Erreur serveur lors de la récupération" });
            }
        }
    }
}
