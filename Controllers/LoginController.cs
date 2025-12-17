using Login.Models;
using Login.Services;
using Microsoft.AspNetCore.Mvc;

namespace Login.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("login")]
        
        public IActionResult Login([FromBody] LoginRequest request)
        {
            var token = _authService.Login(request.UserName, request.Password);

            if(token == null)
            {
                return Unauthorized("Invalid Username or Password");
            }

            return Ok(new LoginResponse 
            { 
                Token = token,
                UserName = request.UserName
                
            });

        }
    }
}