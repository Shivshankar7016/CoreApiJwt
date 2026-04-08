using JwtApiNetCore.Api.Models;

namespace JwtApiNetCore.Services
{
    public interface IJwtTokenService
    {
        LoginResponse? GenerateToken(LoginRequest request);
    }
}
