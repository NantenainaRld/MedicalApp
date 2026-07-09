using MedicalApp.API.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MedicalApp.API.Services
{
    public interface IOrdonnanceService
    {
        Task<IEnumerable<OrdonnanceDTO>> GetAllOrdonnancesAsync();
        Task<OrdonnanceDTO> GetOrdonnanceByIdAsync(int id);
        Task<OrdonnanceDTO> CreateOrdonnanceAsync(OrdonnanceCreateDTO ordonnanceDTO);
        Task<OrdonnanceDTO> UpdateOrdonnanceAsync(int id, OrdonnanceDTO ordonnanceDTO);
        Task<bool> DeleteOrdonnanceAsync(int id);
        Task<IEnumerable<OrdonnanceDTO>> GetOrdonnancesByPatientAsync(int patientId);
        Task<IEnumerable<OrdonnanceDTO>> GetValidOrdonnancesAsync();
        Task<IEnumerable<OrdonnanceDTO>> GetExpiredOrdonnancesAsync();
    }
}
