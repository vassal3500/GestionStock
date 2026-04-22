using System.Security.Claims;
using Service.DTO;

namespace Service.IService
{
    public interface IAuthService
    {
        string GenerateAccessToken(UtilisateurDto user);
        ClaimsPrincipal? ValidateToken(string token);
    }
}
