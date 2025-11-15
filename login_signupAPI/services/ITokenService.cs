using login_signupAPI.Models;

namespace login_signupAPI.Services
{
    public interface ITokenService
    {
        string GenerateJwtToken(ApplicationUser user);
        string GenerateRefreshToken();
    }
}