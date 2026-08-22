using System.Security.Claims;
using MatShop.Domain.UserAgg;

namespace MatShop.Application.Services.Jwt;

public interface IJwtService
{
    string GenerateAccessToken(User user);
    string GenerateRefreshToken();
    ClaimsPrincipal? ValidateToken(string token);
}