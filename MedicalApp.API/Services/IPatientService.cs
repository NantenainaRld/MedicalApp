using MedicalApp.API.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MedicalApp.API.Services
{
    public interface IPatientService
    {
        Task<IEnumerable<PatientDTO>> GetAllPatientsAsync();
        Task<PatientDTO> GetPatientByIdAsync(int id);
        Task<PatientDTO> CreatePatientAsync(PatientCreateDTO patientDTO);
        Task<PatientDTO> UpdatePatientAsync(int id, PatientDTO patientDTO);
        Task<bool> DeletePatientAsync(int id);
        Task<bool> PatientExistsAsync(int id);
        Task<IEnumerable<PatientDTO>> SearchPatientsAsync(string searchTerm);
        Task<int> GetPatientCountAsync();
        Task<IEnumerable<PatientDTO>> GetActivePatientsAsync();
    }
}