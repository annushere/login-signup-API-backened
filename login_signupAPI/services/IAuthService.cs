using login_signupAPI.Models;
using login_signupAPI.Models.DTOs;

namespace login_signupAPI.Services
{
    public interface IAuthService
    {
        Task<AuthenticatedResponse> Login(LoginModel loginModel);
        Task<AuthenticatedResponse> Register(RegisterModel registerModel);
        Task<bool> UserExists(string username, string email);
    }
}