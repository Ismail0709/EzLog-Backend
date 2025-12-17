using System;
using Login.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Http.HttpResults;
using BCrypt.Net;
using Microsoft.Extensions.Logging;

namespace Login.Services
{
    public interface IAuthService
    {
        string? Login(string username, string password);
    }

    public class AuthService : IAuthService
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<AuthService> _logger;

        public AuthService(IConfiguration configuration, ILogger<AuthService> logger)
        {
            _configuration = configuration;
            _logger = logger;
        }

        public string? Login(string username, string password)
        {
            try
            {
                var validUser = _configuration.GetValue<string>("AdminSettings:Username");
                var validPass = _configuration.GetValue<string>("AdminSettings:Password");

                bool isUsernameCorrect = BCrypt.Net.BCrypt.Verify(username, validUser);
                bool isPasswordCorrect = BCrypt.Net.BCrypt.Verify(password, validPass);


                if(!isUsernameCorrect || !isPasswordCorrect)
                {
                    _logger.LogWarning($"Failed login attempt for user: {username}");
                    return null;
                }

                _logger.LogInformation($"User Logged in Successfully: {username}");

                var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration.GetValue<string>("JwtSettings:Key")));
                var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

                var claims = new[]
                {
                    new Claim(ClaimTypes.Name, username),
                    new Claim(ClaimTypes.Role, "Admin")
                };

                var token = new JwtSecurityToken(
                    issuer: _configuration.GetValue<string>("JwtSettings:Issuer"),
                    audience: _configuration.GetValue<string>("JwtSettings:Audience"),
                    expires: DateTime.Now.AddHours(24),
                    claims: claims,
                    signingCredentials: credentials
                );
                return new JwtSecurityTokenHandler().WriteToken(token);
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, "Error occured during logging process");
                throw;
            }
        }
    }
}