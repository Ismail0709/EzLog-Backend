using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Login.Models
{
    public class LoginRequest
    {
        [Required(ErrorMessage = "Username is required")]
        public string UserName { get; set; } = string.Empty;
        [Required(ErrorMessage = "Password is required")]
        public string Password { get; set; } = string.Empty;
    }

    public class LoginResponse
    {
         public string Token { get; set; } = string.Empty;
         public string UserName { get; set; } = string.Empty;
    }
}