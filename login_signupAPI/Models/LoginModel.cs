using System.ComponentModel.DataAnnotations;

namespace login_signupAPI.Models
{
    public class LoginModel
    {
        [Required(ErrorMessage = "Username or Email is required")]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        public bool RememberMe { get; set; } = false;
    }
}