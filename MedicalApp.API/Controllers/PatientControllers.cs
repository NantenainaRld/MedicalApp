using Microsoft.AspNetCore.Mvc;
using MedicalApp.API.DTOs;
using MedicalApp.API.Services;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MedicalApp.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PatientsController : ControllerBase
    {
        private readonly IPatientService _patientService;
        private readonly ILogger<PatientsController> _logger;

        public PatientsController(IPatientService patientService, ILogger<PatientsController> logger)
        {
            _patientService = patientService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<PatientDTO>>> GetAllPatients()
        {
            try
            {
                var patients = await _patientService.GetAllPatientsAsync();
                return Ok(patients);
            }
            catch (System.Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la récupération des patients");
                return StatusCode(500, "Une erreur est survenue lors de la récupération des patients");
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<PatientDTO>> GetPatientById(int id)
        {
            try
            {
                var patient = await _patientService.GetPatientByIdAsync(id);
                return Ok(patient);
            }
            catch (KeyNotFoundException)
            {
                return NotFound($"Patient avec ID {id} non trouvé");
            }
            catch (System.Exception ex)
            {
                _logger.LogError(ex, $"Erreur lors de la récupération du patient {id}");
                return StatusCode(500, $"Une erreur est survenue lors de la récupération du patient {id}");
            }
        }

        [HttpPost]
        public async Task<ActionResult<PatientDTO>> CreatePatient([FromBody] PatientCreateDTO patientDTO)
        {
            try
            {
                var createdPatient = await _patientService.CreatePatientAsync(patientDTO);
                return CreatedAtAction(nameof(GetPatientById), new { id = createdPatient.Id }, createdPatient);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (System.Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la création du patient");
                return StatusCode(500, "Une erreur est survenue lors de la création du patient");
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<PatientDTO>> UpdatePatient(int id, [FromBody] PatientDTO patientDTO)
        {
            try
            {
                if (id != patientDTO.Id)
                {
                    return BadRequest("L'ID du patient ne correspond pas à celui de l'URL");
                }

                var updatedPatient = await _patientService.UpdatePatientAsync(id, patientDTO);
                return Ok(updatedPatient);
            }
            catch (KeyNotFoundException)
            {
                return NotFound($"Patient avec ID {id} non trouvé");
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (System.Exception ex)
            {
                _logger.LogError(ex, $"Erreur lors de la mise à jour du patient {id}");
                return StatusCode(500, $"Une erreur est survenue lors de la mise à jour du patient {id}");
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeletePatient(int id)
        {
            try
            {
                var result = await _patientService.DeletePatientAsync(id);
                if (result)
                {
                    return NoContent();
                }
                return NotFound($"Patient avec ID {id} non trouvé");
            }
            catch (System.Exception ex)
            {
                _logger.LogError(ex, $"Erreur lors de la suppression du patient {id}");
                return StatusCode(500, $"Une erreur est survenue lors de la suppression du patient {id}");
            }
        }

        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<PatientDTO>>> SearchPatients([FromQuery] string term)
        {
            try
            {
                var patients = await _patientService.SearchPatientsAsync(term);
                return Ok(patients);
            }
            catch (System.Exception ex)
            {
                _logger.LogError(ex, $"Erreur lors de la recherche de patients");
                return StatusCode(500, "Une erreur est survenue lors de la recherche");
            }
        }

        [HttpGet("count")]
        public async Task<ActionResult<int>> GetPatientCount()
        {
            try
            {
                var count = await _patientService.GetPatientCountAsync();
                return Ok(count);
            }
            catch (System.Exception ex)
            {
                _logger.LogError(ex, "Erreur lors du comptage des patients");
                return StatusCode(500, "Une erreur est survenue lors du comptage des patients");
            }
        }
    }
}