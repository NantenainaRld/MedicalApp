using MedicalApp.API.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MedicalApp.API.Services
{
    public interface IHospitalisationService
    {
        Task<IEnumerable<HospitalisationDTO>> GetAllAsync();
        Task<HospitalisationDTO> GetByIdAsync(int id);
        Task<HospitalisationDTO> CreateAsync(HospitalisationCreateDTO dto);
        Task<HospitalisationDTO> UpdateAsync(HospitalisationDTO dto);
        Task<bool> DeleteAsync(int id);
        Task SortirPatientAsync(int id);
        Task<IEnumerable<HospitalisationDTO>> GetByPatientAsync(int patientId);
        Task<IEnumerable<HospitalisationDTO>> GetActivesAsync();
    }
}
