using Google.Apis.Auth;
using JwtRefreshAuth.Data;
using System.Security.Cryptography;

namespace JwtRefreshAuth.Service
{
    public class TokenService
    {
        private readonly IConfiguration _configuration;
        private readonly ApplicationDbContext _dbContext;
        public TokenService(IConfiguration configuration, ApplicationDbContext dbContext)
        {
            _configuration = configuration;
            _dbContext = dbContext;
        }
        public string GenerateAccessToken(Model.User user)
        {
            var securityKey = new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(_configuration["JwtSettings:SecurityKey"]));
            var credentials = new Microsoft.IdentityModel.Tokens.SigningCredentials(securityKey, Microsoft.IdentityModel.Tokens.SecurityAlgorithms.HmacSha256);
            var claims = new[]
            {
                new System.Security.Claims.Claim(System.Security.Claims.ClaimTypes.Name, user.Username),
                new System.Security.Claims.Claim(System.Security.Claims.ClaimTypes.Role, user.Role)
            };
            var token = new System.IdentityModel.Tokens.Jwt.JwtSecurityToken(
                issuer: _configuration["JwtSettings:Issuer"],
                audience: _configuration["JwtSettings:Audience"],
                claims: claims,
                expires: DateTime.Now.AddMinutes(Convert.ToDouble(_configuration["JwtSettings:AccessTokenExpirationMinutes"])),
                signingCredentials: credentials
            );
            return new System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler().WriteToken(token);
        }
        public string GenerateRefreshToken(int userId)
        {

            var tokenId = Guid.NewGuid().ToString();
            var refreshToken = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));

            var expirationDays = Convert.ToInt32(_configuration["JwtSettings:RefreshTokenExpirationDays"]);
            var expirationDate = DateTime.Now.AddDays(expirationDays);
            var token = new Model.RefreshToken
            {
                UserId = userId,
                TokenId = tokenId,
                RefreshUserToken = refreshToken
            };
            _dbContext.RefreshToken.Add(token);
            _dbContext.SaveChanges();
            return token.RefreshUserToken;
        }
        public Model.RefreshToken GetRefreshToken(string refreshToken)
        {
            return _dbContext.RefreshToken.FirstOrDefault(rt => rt.RefreshUserToken == refreshToken);
        } 

        public void DeleteRefreshToken(Model.RefreshToken refreshToken)
        {
            _dbContext.RefreshToken.Remove(refreshToken);
            _dbContext.SaveChanges();
        }

        public async Task<GoogleJsonWebSignature.Payload> ValidateGoogleTokenAsync(string googleToken)
        {
            var settings = new GoogleJsonWebSignature.ValidationSettings()
            {
                Audience = new List<string>() { _configuration["GoogleAuth:ClientId"] }
            };
            try
            {
                var payLoad = await GoogleJsonWebSignature.ValidateAsync(googleToken, settings);
                return payLoad;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Invalid Google token.");
                return null;
            }

        }
    }
}
