using MedicalApp.API.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MedicalApp.API.Services
{
    public interface IRendezVousService
    {
        Task<IEnumerable<RendezVousDTO>> GetAllRendezVousAsync();
        Task<RendezVousDTO> GetRendezVousByIdAsync(int id);
        Task<RendezVousDTO> CreateRendezVousAsync(RendezVousCreateDTO rendezVousDTO);
        Task UpdateRendezVousStatusAsync(int id, string status);
        Task CancelRendezVousAsync(int id);
        Task<IEnumerable<RendezVousDTO>> GetRendezVousByMedecinAsync(int medecinId);
        Task<IEnumerable<RendezVousDTO>> GetRendezVousByPatientAsync(int patientId);
        Task<IEnumerable<RendezVousDTO>> GetTodayRendezVousAsync();
        Task<bool> RendezVousExistsAsync(int id);
    }
}
