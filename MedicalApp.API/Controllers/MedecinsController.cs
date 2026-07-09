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
    public class MedecinsController : ControllerBase
    {
        private readonly IMedecinService _medecinService;
        private readonly ILogger<MedecinsController> _logger;

        public MedecinsController(IMedecinService medecinService, ILogger<MedecinsController> logger)
        {
            _medecinService = medecinService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<MedecinDTO>>> GetAll()
        {
            try
            {
                var medecins = await _medecinService.GetAllMedecinsAsync();
                return Ok(medecins);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la récupération des médecins");
                return StatusCode(500, new { message = "Erreur serveur lors de la récupération des médecins" });
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<MedecinDTO>> GetById(int id)
        {
            try
            {
                var medecin = await _medecinService.GetMedecinByIdAsync(id);
                return Ok(medecin);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erreur lors de la récupération du médecin {id}");
                return StatusCode(500, new { message = "Erreur serveur lors de la récupération" });
            }
        }

        [HttpPost]
        public async Task<ActionResult<MedecinDTO>> Create([FromBody] MedecinCreateDTO dto)
        {
            try
            {
                // Validation
                if (string.IsNullOrWhiteSpace(dto.Nom))
                    return BadRequest(new { message = "Le nom est obligatoire" });
                
                if (string.IsNullOrWhiteSpace(dto.Prenom))
                    return BadRequest(new { message = "Le prénom est obligatoire" });
                
                if (string.IsNullOrWhiteSpace(dto.Specialite))
                    return BadRequest(new { message = "La spécialité est obligatoire" });
                
                if (string.IsNullOrWhiteSpace(dto.Telephone))
                    return BadRequest(new { message = "Le téléphone est obligatoire" });
                
                if (string.IsNullOrWhiteSpace(dto.Email))
                    return BadRequest(new { message = "L'email est obligatoire" });

                var result = await _medecinService.CreateMedecinAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la création du médecin");
                return StatusCode(500, new { message = "Erreur serveur lors de la création" });
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<MedecinDTO>> Update(int id, [FromBody] MedecinDTO dto)
        {
            try
            {
                if (id != dto.Id)
                {
                    return BadRequest(new { message = "L'ID de l'URL ne correspond pas à l'ID de l'objet" });
                }

                var result = await _medecinService.UpdateMedecinAsync(id, dto);
                return Ok(result);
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
                _logger.LogError(ex, $"Erreur lors de la mise à jour du médecin {id}");
                return StatusCode(500, new { message = "Erreur serveur lors de la mise à jour" });
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            try
            {
                var result = await _medecinService.DeleteMedecinAsync(id);
                if (!result)
                {
                    return NotFound(new { message = $"Médecin avec l'ID {id} non trouvé" });
                }
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erreur lors de la suppression du médecin {id}");
                return StatusCode(500, new { message = "Erreur serveur lors de la suppression" });
            }
        }

        [HttpGet("specialites")]
        public async Task<ActionResult<IEnumerable<string>>> GetSpecialites()
        {
            try
            {
                var specialites = await _medecinService.GetSpecialitesAsync();
                return Ok(specialites);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la récupération des spécialités");
                return StatusCode(500, new { message = "Erreur serveur lors de la récupération des spécialités" });
            }
        }
    }
}
