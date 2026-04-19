using System.Security.Claims;
using WebServerBL.Entities;

namespace WebServerBL.Services.IServices
{
    public interface IJwtTokenGenerator
    {
        string GenerateToken(ApplicationUser applicationUser, IEnumerable<string> roles);
        ClaimsPrincipal ValidateToken(string token);
    }
}
