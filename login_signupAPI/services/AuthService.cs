using Microsoft.AspNetCore.Identity;
using login_signupAPI.Models;
using login_signupAPI.Models.DTOs;
using System.Security.Claims;


namespace login_signupAPI.Services
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ITokenService _tokenService;
        private readonly IConfiguration _configuration;

        public AuthService(
            UserManager<ApplicationUser> userManager,
            ITokenService tokenService,
            IConfiguration configuration)
        {
            _userManager = userManager;
            _tokenService = tokenService;
            _configuration = configuration;
        }

        public async Task<AuthenticatedResponse> Login(LoginModel loginModel)
        {
            // Find user by username or email
            var user = await _userManager.FindByNameAsync(loginModel.Username) ??
                      await _userManager.FindByEmailAsync(loginModel.Username);

            if (user == null || !await _userManager.CheckPasswordAsync(user, loginModel.Password))
            {
                throw new UnauthorizedAccessException("Invalid username/email or password");
            }

            return new AuthenticatedResponse
            {
                Token = _tokenService.GenerateJwtToken(user),
                RefreshToken = _tokenService.GenerateRefreshToken(),
                Expiration = DateTime.UtcNow.AddMinutes(
                    Convert.ToDouble(_configuration["JwtSettings:DurationInMinutes"]))
            };
        }

        public async Task<AuthenticatedResponse> Register(RegisterModel registerModel)
        {
            if (await UserExists(registerModel.Username, registerModel.Email))
            {
                throw new ApplicationException("Username or email already exists");
            }

            var user = new ApplicationUser
            {
                UserName = registerModel.Username,
                Email = registerModel.Email,
                SecurityStamp = Guid.NewGuid().ToString()
            };

            var result = await _userManager.CreateAsync(user, registerModel.Password);

            if (!result.Succeeded)
            {
                throw new ApplicationException(
                    string.Join(", ", result.Errors.Select(e => e.Description)));
            }

            // Add default role if needed
            // await _userManager.AddToRoleAsync(user, "User");

            return new AuthenticatedResponse
            {
                Token = _tokenService.GenerateJwtToken(user),
                RefreshToken = _tokenService.GenerateRefreshToken(),
                Expiration = DateTime.UtcNow.AddMinutes(
                    Convert.ToDouble(_configuration["JwtSettings:DurationInMinutes"]))
            };
        }

        public async Task<bool> UserExists(string username, string email)
        {
            return await _userManager.FindByNameAsync(username) != null ||
                   await _userManager.FindByEmailAsync(email) != null;
        }
    }
}