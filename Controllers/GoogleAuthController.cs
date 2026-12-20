using JwtRefreshAuth.Data;
using JwtRefreshAuth.Model;
using JwtRefreshAuth.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace JwtRefreshAuth.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GoogleAuthController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly ApplicationDbContext _dbContext;
        private readonly TokenService _tokenService;
        public GoogleAuthController(IConfiguration configuration, ApplicationDbContext dbContext, TokenService tokenService)
        {
            _configuration = configuration;
            _dbContext = dbContext;
            _tokenService = tokenService;
        }
        [HttpPost("login")]
        public async Task<IActionResult> GoogleLogin([FromBody] GoogleLoginRequest googleToken)
        {
            // Validate the Google token and retrieve user information
            var googleUser = await _tokenService.ValidateGoogleTokenAsync(googleToken.IdToken);
            if (googleUser == null)
            {
                return Unauthorized("Invalid Google token.");
            }
            // Check if the user exists in the database
            var existingUser = _dbContext.Users.FirstOrDefault(u => u.Username == googleUser.Email);
            if (existingUser == null)
            {
                // Register the user if they don't exist
                existingUser = new Model.User
                {
                    Username = googleUser.Email,
                    Password = "", // No password for Google-authenticated users
                    Role = "User" // Default role for Google-authenticated users
                };
                _dbContext.Users.Add(existingUser);
                await _dbContext.SaveChangesAsync();
            }
            // Generate access and refresh tokens
            var accessToken = _tokenService.GenerateAccessToken(existingUser);
            var refreshToken = _tokenService.GenerateRefreshToken(existingUser.Id);
            return Ok(new Model.TokenModel { AccessToken = accessToken, RefreshToken = refreshToken });
        }   
    }
}
