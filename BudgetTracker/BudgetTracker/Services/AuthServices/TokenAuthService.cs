using BudgetTracker.Models.DatabaseModels;
using BudgetTracker.Services.AuthServices.Interfaces;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace BudgetTracker.Services.AuthServices
{
    public sealed class TokenAuthService : ITokenAuthService
    {
        private readonly string _secretKey;
        private readonly int _tokenExpiriationInDays;
        private readonly string _issuer;
        private readonly string _audience;

        public TokenAuthService(IConfiguration config)
        {
            _secretKey = config["Jwt:SecretKey"]!;
            _tokenExpiriationInDays = config.GetValue<int>("Jwt:ExpiriationInDays");
            _issuer = config["Jwt:Issuer"]!;
            _audience = config["Jwt:Audience"]!;
        }

        public string CreateRefreshToken()
        {
            var refreshToken = "";
            using (var genNumbers = RandomNumberGenerator.Create())
            {
                byte[] array = new byte[512];
                genNumbers.GetBytes(array);
                refreshToken = Convert.ToBase64String(array);
            }

            return refreshToken;
        }

        public string CreateAccessToken(UserModel user)
        {
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_secretKey));
            var credintionals = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var tokenDescriptior = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(
                [
                    new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                    new Claim(JwtRegisteredClaimNames.Email, user.Email),
                    new Claim("email_verified", user.IsEmailConfirmed.ToString()),
                ]),
                Expires = DateTime.UtcNow.AddDays(_tokenExpiriationInDays),
                SigningCredentials = credintionals,
                Issuer = _issuer,
                Audience = _audience
            };

            var handler = new JsonWebTokenHandler();
            return handler.CreateToken(tokenDescriptior);
        }

        public string ValidateTokens()
        {
            throw new NotImplementedException();
        }
    }
}
