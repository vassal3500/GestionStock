using System.Security.Claims;
using Service.DTO;
using Service.IService;

namespace Service.Service
{
    public class AuthService : IAuthService
    {
        public string GenerateAccessToken(UtilisateurDto user)
        {
            // Retourner un token simplifié pour le développement
            return Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes($"{user.Id}:{user.Email}:{DateTime.UtcNow.AddHours(1)}"));
        }

        public ClaimsPrincipal? ValidateToken(string token)
        {
            try
            {
                var decoded = System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(token));
                var parts = decoded.Split(':');
                if (parts.Length != 3) return null;

                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.NameIdentifier, parts[0]),
                    new Claim(ClaimTypes.Email, parts[1])
                };

                var identity = new ClaimsIdentity(claims, "basic");
                return new ClaimsPrincipal(identity);
            }
            catch
            {
                return null;
            }
        }
    }
}
