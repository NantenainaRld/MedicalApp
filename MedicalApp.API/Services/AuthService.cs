using MedicalApp.API.Data;
using MedicalApp.API.DTOs;
using MedicalApp.API.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;

namespace MedicalApp.API.Services
{
    public class AuthService : IAuthService
    {
        private readonly ApplicationDbContext _context;
        private readonly JwtService _jwtService;
        private readonly ILogger<AuthService> _logger;

        public AuthService(ApplicationDbContext context, JwtService jwtService, ILogger<AuthService> logger)
        {
            _context = context;
            _jwtService = jwtService;
            _logger = logger;
        }

        public async Task<AuthResponseDTO> LoginAsync(LoginDTO loginDTO)
        {
            try
            {
                // Vérifier si l'utilisateur existe
                var user = await _context.Users
                    .FirstOrDefaultAsync(u => u.Email == loginDTO.Email && u.EstActif);

                if (user == null)
                {
                    throw new UnauthorizedAccessException("Email ou mot de passe incorrect");
                }

                // Vérifier le mot de passe
                if (!BCrypt.Net.BCrypt.Verify(loginDTO.Password, user.PasswordHash))
                {
                    throw new UnauthorizedAccessException("Email ou mot de passe incorrect");
                }

                // Générer le token
                var token = _jwtService.GenerateToken(user.Email, user.Role, user.Nom, user.Prenom);

                return new AuthResponseDTO
                {
                    Token = token,
                    Email = user.Email,
                    Role = user.Role,
                    Nom = user.Nom,
                    Prenom = user.Prenom,
                    Expiration = DateTime.UtcNow.AddHours(8)
                };
            }
            catch (UnauthorizedAccessException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la connexion");
                throw new ApplicationException("Impossible de se connecter");
            }
        }

        public async Task<AuthResponseDTO> RegisterAsync(RegisterDTO registerDTO)
        {
            try
            {
                // Vérifier si l'utilisateur existe déjà
                if (await UserExistsAsync(registerDTO.Email))
                {
                    throw new InvalidOperationException("Cet email est déjà utilisé");
                }

                // Hasher le mot de passe
                var passwordHash = BCrypt.Net.BCrypt.HashPassword(registerDTO.Password);

                var user = new User
                {
                    Email = registerDTO.Email,
                    PasswordHash = passwordHash,
                    Nom = registerDTO.Nom,
                    Prenom = registerDTO.Prenom,
                    Role = registerDTO.Role,
                    DateCreation = DateTime.UtcNow,
                    EstActif = true
                };

                await _context.Users.AddAsync(user);
                await _context.SaveChangesAsync();

                // Générer le token
                var token = _jwtService.GenerateToken(user.Email, user.Role, user.Nom, user.Prenom);

                return new AuthResponseDTO
                {
                    Token = token,
                    Email = user.Email,
                    Role = user.Role,
                    Nom = user.Nom,
                    Prenom = user.Prenom,
                    Expiration = DateTime.UtcNow.AddHours(8)
                };
            }
            catch (InvalidOperationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de l'inscription");
                throw new ApplicationException("Impossible de créer le compte");
            }
        }

        public async Task<bool> UserExistsAsync(string email)
        {
            return await _context.Users.AnyAsync(u => u.Email == email);
        }
    }
}
