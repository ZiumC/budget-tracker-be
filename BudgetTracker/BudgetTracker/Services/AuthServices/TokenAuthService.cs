using BudgetTracker.Infrastructure.Status;
using BudgetTracker.Models.DatabaseModels.AuthorizationDb;
using BudgetTracker.Models.Dtos.User;
using BudgetTracker.Repositories.Interfaces;
using BudgetTracker.Services.AuthServices.Interfaces;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace BudgetTracker.Services.AuthServices
{
    public sealed class TokenAuthService : ITokenAuthService
    {
        private readonly ITokenRepository _tokenRepository;
        private readonly string _secretKey;
        private readonly int _tokenExpiriationInDays;
        private readonly string _issuer;
        private readonly string _audience;

        public TokenAuthService(
            ITokenRepository tokenRepository,
            IConfiguration config)
        {
            _tokenRepository = tokenRepository;
            _secretKey = config["Jwt:SecretKey"]!;
            _tokenExpiriationInDays = config.GetValue<int>("Jwt:ExpiriationInDays");
            _issuer = config["Jwt:Issuer"]!;
            _audience = config["Jwt:Audience"]!;
        }

        public ServiceStatus<string> CreateRefreshToken()
        {
            var refreshToken = "";
            using (var genNumbers = RandomNumberGenerator.Create())
            {
                byte[] array = new byte[512];
                genNumbers.GetBytes(array);
                refreshToken = Convert.ToBase64String(array);
            }

            return new ServiceStatus<string>
            {
                Status = Status.SUCCESS,
                Result = refreshToken,
            };
        }

        public ServiceStatus<string> CreateAccessToken(UserDto user)
        {
            SecurityTokenDescriptor tokenDescriptior = null;
            try
            {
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
            }
            catch (Exception ex)
            {
                return new ServiceStatus<string>
                {
                    Status = Status.FAILURE,
                    Message = ex.Message
                };
            }

            return new ServiceStatus<string>
            {
                Status = Status.SUCCESS,
                Result = new JsonWebTokenHandler().CreateToken(tokenDescriptior)
            };
        }

        public ServiceStatus<ClaimsPrincipal> GetTokenPrincipal(JwtDto jwt)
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
                return new ServiceStatus<ClaimsPrincipal>
                {
                    Status = Status.INVALID_ACCESS_TOKEN,
                    Message = "Invalid token"
                };
            }

            return new ServiceStatus<ClaimsPrincipal>
            {
                Status = Status.SUCCESS,
                Result = principal
            };
        }

        public async Task<ServiceStatus<bool>> RevocateTokenAsync(HttpContext context)
        {
            string tokenToRevocate;
            var headerToken = context.Request.Headers["Authorization"];
            var cookieToken = context.Request.Cookies["Authorization"];

            if (!string.IsNullOrEmpty(cookieToken))
            {
                tokenToRevocate = cookieToken;
            }
            else if (!string.IsNullOrEmpty(headerToken.ToString()))
            {
                tokenToRevocate = headerToken.ToString();
            }
            else
            {
                return new ServiceStatus<bool>
                {
                    Status = Status.NOT_FOUND,
                    Result = false
                };
            }

            string[] token = tokenToRevocate.Split(" ");
            bool result = await _tokenRepository.SaveTokenAsync(new JwtTokenModel
            {
                Type = token.Length > 0 ? token[0] : null,
                AccessToken = token.Length > 0 ? token[1] : token[0],
                DateCreated = DateTime.Now,
            });

            if (!result)
            {
                return new ServiceStatus<bool>
                {
                    Status = Status.ENTITY_FAILURE,
                    Result = false
                };
            }

            return new ServiceStatus<bool>
            {
                Status = Status.SUCCESS,
                Result = true
            };
        }
    }
}
