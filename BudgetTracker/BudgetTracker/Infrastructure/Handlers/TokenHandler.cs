using BudgetTracker.Models.Dtos.Auth;
using BudgetTracker.Models.Dtos.User;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace BudgetTracker.Infrastructure.Handlers
{
    public sealed class TokenHandler
    {
        private readonly string _secretKey;
        private readonly int _tokenExpiriationInDays;
        private readonly string _issuer;
        private readonly string _audience;

        public TokenHandler(IConfiguration config)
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
                byte[] array = new byte[256];
                genNumbers.GetBytes(array);
                refreshToken = Convert.ToBase64String(array);
            }

            return refreshToken;
        }


        public string CreateAccessToken(GetUserDto user)
        {
            SecurityTokenDescriptor tokenDescriptior;
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_secretKey));
            var credintionals = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            tokenDescriptior = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(
                [
                    new Claim(Microsoft.IdentityModel.JsonWebTokens.JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                    new Claim(Microsoft.IdentityModel.JsonWebTokens.JwtRegisteredClaimNames.Email, user.Email),
                    new Claim("email_verified", user.IsEmailConfirmed.ToString()),
                ]),
                Expires = DateTime.UtcNow.AddDays(_tokenExpiriationInDays),
                SigningCredentials = credintionals,
                Issuer = _issuer,
                Audience = _audience
            };

            return new JsonWebTokenHandler().CreateToken(tokenDescriptior);
        }

        public ClaimsPrincipal GetTokenPrincipal(JwtDto jwt)
        {
            var parameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = false,
                ValidIssuer = _issuer,
                ValidAudience = _audience,
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_secretKey))
            };

            SecurityToken securityToken;
            ClaimsPrincipal principal = new JwtSecurityTokenHandler()
                .ValidateToken(jwt.AccessToken, parameters, out securityToken);

            var jwtSecurityToken = securityToken as JwtSecurityToken;

            if (jwtSecurityToken == null ||
                !jwtSecurityToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha256, StringComparison.InvariantCultureIgnoreCase))
            {
                throw new ArgumentException("Invalid token");
            }

            return principal;
        }

        public static JwtDto? GetTokenFromContext(HttpContext context)
        {
            JwtDto jwt;
            var headerToken = context.Request.Headers["Authorization"];
            var refreshHeaderToken = context.Request.Headers["RefreshToken"];
            var cookieAccessToken = context.Request.Cookies["AccessToken"];
            var cookieRefreshToken = context.Request.Cookies["RefreshToken"];

            if (!string.IsNullOrEmpty(cookieAccessToken))
            {
                jwt = new JwtDto
                {
                    AccessToken = cookieAccessToken,
                    RefreshToken = cookieRefreshToken!,
                    Expires = 0
                };
            }
            else if (!string.IsNullOrEmpty(headerToken.ToString()))
            {
                jwt = new JwtDto
                {
                    AccessToken = headerToken.ToString().Split(" ")[1],
                    RefreshToken = refreshHeaderToken!,
                    Expires = 0
                };
            }
            else
            {
                return null;
            }

            return jwt;
        }
    }
}
