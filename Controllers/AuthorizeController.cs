using JwtRefreshAuth.Data;
using JwtRefreshAuth.Model;
using JwtRefreshAuth.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace JwtRefreshAuth.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthorizeController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly ApplicationDbContext _dbContext;
        private readonly TokenService _tokenService;
        public AuthorizeController(IConfiguration configuration, ApplicationDbContext dbContext, TokenService tokenService)
        {
            _configuration = configuration;
            _dbContext = dbContext;
            _tokenService = tokenService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(User user)
        {
            if (_dbContext.Users.Any(u => u.Username == user.Username))
            {
                return BadRequest("Username already exists.");
            }
            _dbContext.Users.Add(user);
            await _dbContext.SaveChangesAsync();
            return Ok("User registered successfully.");
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(User user)
        {
            var existingUser = _dbContext.Users.FirstOrDefault(u => u.Username == user.Username && u.Password == user.Password);
            if (existingUser == null)
            {
                return Unauthorized("Invalid username or password.");
            }

            var accessToken = _tokenService.GenerateAccessToken(existingUser);
            var refreshToken = _tokenService.GenerateRefreshToken(existingUser.Id);
            return Ok(new TokenModel { AccessToken = accessToken, RefreshToken = refreshToken });
        }
        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh([FromBody] TokenModel model)
        {
            var existingRefreshToken = _tokenService.GetRefreshToken(model.RefreshToken);
            if (existingRefreshToken == null)
            {
                return Unauthorized("Invalid refresh token.");
            }

            var user = _dbContext.Users.FirstOrDefault(u => u.Id == existingRefreshToken.UserId);
            if (user == null)
            {
                return Unauthorized("User not found.");
            }

            var newAccessToken = _tokenService.GenerateAccessToken(user);
            var newRefreshToken = _tokenService.GenerateRefreshToken(user.Id);

            _tokenService.DeleteRefreshToken(existingRefreshToken);
            return Ok(new TokenModel { AccessToken = newAccessToken, RefreshToken = newRefreshToken });
        }

    }
}
