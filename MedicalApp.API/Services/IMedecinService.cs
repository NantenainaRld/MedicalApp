using MedicalApp.API.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MedicalApp.API.Services
{
    public interface IMedecinService
    {
        Task<IEnumerable<MedecinDTO>> GetAllMedecinsAsync();
        Task<MedecinDTO> GetMedecinByIdAsync(int id);
        Task<MedecinDTO> CreateMedecinAsync(MedecinCreateDTO medecinDTO);
        Task<MedecinDTO> UpdateMedecinAsync(int id, MedecinDTO medecinDTO);
        Task<bool> DeleteMedecinAsync(int id);
        Task<IEnumerable<string>> GetSpecialitesAsync();
        Task<bool> MedecinExistsAsync(int id);
    }
}
