using MedicalApp.API.Services;
using Microsoft.AspNetCore.Http;
using System.Linq;
using System.Threading.Tasks;

namespace MedicalApp.API.Middleware
{
    public class JwtMiddleware
    {
        private readonly RequestDelegate _next;

        public JwtMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context, JwtService jwtService)
        {
            var token = context.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();

            if (token != null && jwtService.ValidateToken(token))
            {
                // Le token est valide, l'utilisateur est authentifié
                // Les claims seront extraits automatiquement par le middleware JWT
            }

            await _next(context);
        }
    }
}
