// Models/ApplicationUser.cs
using Microsoft.AspNetCore.Identity;

namespace login_signupAPI.Models
{
    public class ApplicationUser : IdentityUser
    {
      public string FullName { get; set; } = string.Empty;
    }
}