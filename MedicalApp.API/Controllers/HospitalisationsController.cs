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
    public class HospitalisationsController : ControllerBase
    {
        private readonly IHospitalisationService _hospitalisationService;
        private readonly ILogger<HospitalisationsController> _logger;

        public HospitalisationsController(IHospitalisationService hospitalisationService, ILogger<HospitalisationsController> logger)
        {
            _hospitalisationService = hospitalisationService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<HospitalisationDTO>>> GetAll()
        {
            try
            {
                var hospitalisations = await _hospitalisationService.GetAllAsync();
                return Ok(hospitalisations);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la récupération des hospitalisations");
                return StatusCode(500, new { message = "Erreur serveur lors de la récupération des hospitalisations" });
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<HospitalisationDTO>> GetById(int id)
        {
            try
            {
                var hospitalisation = await _hospitalisationService.GetByIdAsync(id);
                return Ok(hospitalisation);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erreur lors de la récupération de l'hospitalisation {id}");
                return StatusCode(500, new { message = "Erreur serveur lors de la récupération" });
            }
        }

        [HttpPost]
        public async Task<ActionResult<HospitalisationDTO>> Create([FromBody] HospitalisationCreateDTO dto)
        {
            try
            {
                var result = await _hospitalisationService.CreateAsync(dto);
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
                _logger.LogError(ex, "Erreur lors de la création de l'hospitalisation");
                return StatusCode(500, new { message = "Erreur serveur lors de la création" });
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<HospitalisationDTO>> Update(int id, [FromBody] HospitalisationDTO dto)
        {
            try
            {
                if (id != dto.Id)
                {
                    return BadRequest(new { message = "L'ID de l'URL ne correspond pas à l'ID de l'objet" });
                }

                var result = await _hospitalisationService.UpdateAsync(dto);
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
                _logger.LogError(ex, $"Erreur lors de la mise à jour de l'hospitalisation {id}");
                return StatusCode(500, new { message = "Erreur serveur lors de la mise à jour" });
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            try
            {
                var result = await _hospitalisationService.DeleteAsync(id);
                if (!result)
                {
                    return NotFound(new { message = $"Hospitalisation avec l'ID {id} non trouvée" });
                }
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erreur lors de la suppression de l'hospitalisation {id}");
                return StatusCode(500, new { message = "Erreur serveur lors de la suppression" });
            }
        }

        [HttpPut("{id}/sortie")]
        public async Task<ActionResult> SortirPatient(int id)
        {
            try
            {
                await _hospitalisationService.SortirPatientAsync(id);
                return Ok(new { message = "Patient sorti avec succès" });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erreur lors de la sortie du patient {id}");
                return StatusCode(500, new { message = "Erreur serveur lors de la sortie du patient" });
            }
        }

        [HttpGet("patient/{patientId}")]
        public async Task<ActionResult<IEnumerable<HospitalisationDTO>>> GetByPatient(int patientId)
        {
            try
            {
                var hospitalisations = await _hospitalisationService.GetByPatientAsync(patientId);
                return Ok(hospitalisations);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erreur lors de la récupération des hospitalisations du patient {patientId}");
                return StatusCode(500, new { message = "Erreur serveur lors de la récupération" });
            }
        }

        [HttpGet("actives")]
        public async Task<ActionResult<IEnumerable<HospitalisationDTO>>> GetActives()
        {
            try
            {
                var hospitalisations = await _hospitalisationService.GetActivesAsync();
                return Ok(hospitalisations);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la récupération des hospitalisations actives");
                return StatusCode(500, new { message = "Erreur serveur lors de la récupération" });
            }
        }
    }
}
