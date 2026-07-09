using MedicalApp.API.DTOs;
using System.Threading.Tasks;

namespace MedicalApp.API.Services
{
    public interface IAuthService
    {
        Task<AuthResponseDTO> LoginAsync(LoginDTO loginDTO);
        Task<AuthResponseDTO> RegisterAsync(RegisterDTO registerDTO);
        Task<bool> UserExistsAsync(string email);
    }
}
