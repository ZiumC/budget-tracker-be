using BudgetTracker.Infrastructure.Handlers;
using BudgetTracker.Infrastructure.Security;
using BudgetTracker.Infrastructure.Status;
using BudgetTracker.Models.Dtos.Auth;
using BudgetTracker.Repositories.Interfaces;
using BudgetTracker.Services.AuthServices.Interfaces;
using Microsoft.AspNetCore.DataProtection;
using System.Security.Claims;

namespace BudgetTracker.Services.AuthServices
{
    public class TotpService : ITotpService
    {
        private readonly Security _security;
        private readonly IUserRepository _userAppService;
        private readonly ILogger _logger;
        private readonly IConfiguration _config;
        private readonly string _applicationName;

        public TotpService(
            IDataProtectionProvider protector,
            IUserRepository userAppService,
            IConfiguration config,
            ILogger<TotpService> logger)
        {
            _security = new Security(protector.CreateProtector("TotpSecrets.v1"));
            _userAppService = userAppService;
            _applicationName = config["Application:Name"] ?? "Budget";
            _config = config;
            _logger = logger;
        }

        public async Task<ServiceStatus<bool>> Disable2FaAsync(
            HttpContext context,
            string code)
        {
            var jwt = TokenHandler.GetTokenFromContext(context);
            if (jwt == null)
            {
                return new ServiceStatus<bool>
                {
                    Status = Status.NOT_FOUND,
                    Message = _config["Application:ErrorMessages:TokenNotExist"],
                    Result = false
                };
            }

            var tokenHandler = new TokenHandler(_config);
            ClaimsPrincipal tokenPrincipals;
            try
            {
                tokenPrincipals = tokenHandler.GetTokenPrincipal(jwt);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return new ServiceStatus<bool>
                {
                    Status = Status.ENTITY_FAILURE,
                    Message = _config["Application:ErrorMessages:Failure"]
                };
            }

            var email = tokenPrincipals.Claims
                .Where(c => c.Type == ClaimTypes.Email)
                .Select(x => x.Value)
                .FirstOrDefault();
            var userId = tokenPrincipals.Claims
                .Where(c => c.Type == ClaimTypes.NameIdentifier)
                .Select(x => x.Value)
                .FirstOrDefault();

            if (email == null || userId == null)
            {
                return new ServiceStatus<bool>
                {
                    Status = Status.UNAUTHORIZED,
                    Message = _config["Application:ErrorMessages:2FA:Unauthorized"],
                    Result = false
                };
            }

            var userEntity = await _userAppService
                .GetUserByEmailOrLogin(email);
            if (userEntity == null)
            {
                return new ServiceStatus<bool>
                {
                    Status = Status.UNAUTHORIZED,
                    Message = _config["Application:ErrorMessages:2FA:Unauthorized"],
                    Result = false
                };
            }

            if (!userEntity.IsEnabled2Fa)
            {
                return new ServiceStatus<bool>
                {
                    Status = Status.OTP_ALREADY_DISABLED,
                    Message = _config["Application:ErrorMessages:2FA:AlreadyDisabled"],
                    Result = false
                };
            }


            if (string.IsNullOrEmpty(userEntity.TotpSecret))
            {
                return new ServiceStatus<bool>
                {
                    Status = Status.OTP_NOT_FOUND,
                    Message = _config["Application:ErrorMessages:2FA:OtpNotFound"],
                    Result = false
                };
            }

            var unprotectedSecret = _security.UnprotectTotpSecret(userEntity.TotpSecret);
            bool isVerified = _security.VerifyTotp(
                unprotectedSecret,
                code,
                allowedWindow: 1);
            if (!isVerified)
            {
                return new ServiceStatus<bool>
                {
                    Status = Status.OTP_INVALID_CODE,
                    Message = _config["Application:ErrorMessages:2FA:InvalidCode"],
                    Result = false
                };
            }

            userEntity.IsEnabled2Fa = false;
            userEntity.TotpSecret = null;
            bool isUserUpdated = await _userAppService
                .UpdateUserDataAsync(userEntity);
            if (!isUserUpdated)
            {
                return new ServiceStatus<bool>
                {
                    Status = Status.ENTITY_FAILURE,
                    Message = _config["Application:ErrorMessages:Failure"]
                };
            }

            return new ServiceStatus<bool>
            {
                Status = Status.SUCCESS,
                Result = true
            };
        }

        public async Task<ServiceStatus<bool>> Enable2FaAsync(
            HttpContext context,
            string code)
        {
            var jwt = TokenHandler.GetTokenFromContext(context);
            if (jwt == null)
            {
                return new ServiceStatus<bool>
                {
                    Status = Status.NOT_FOUND,
                    Message = _config["Application:ErrorMessages:TokenNotExist"],
                    Result = false
                };
            }

            var tokenHandler = new TokenHandler(_config);
            ClaimsPrincipal tokenPrincipals;
            try
            {
                tokenPrincipals = tokenHandler.GetTokenPrincipal(jwt);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return new ServiceStatus<bool>
                {
                    Status = Status.ENTITY_FAILURE,
                    Message = _config["Application:ErrorMessages:Failure"]
                };
            }

            var email = tokenPrincipals.Claims
                .Where(c => c.Type == ClaimTypes.Email)
                .Select(x => x.Value)
                .FirstOrDefault();
            var userId = tokenPrincipals.Claims
                .Where(c => c.Type == ClaimTypes.NameIdentifier)
                .Select(x => x.Value)
                .FirstOrDefault();

            if (email == null || userId == null)
            {
                return new ServiceStatus<bool>
                {
                    Status = Status.UNAUTHORIZED,
                    Message = _config["Application:ErrorMessages:2FA:Unauthorized"],
                    Result = false
                };
            }

            var userEntity = await _userAppService
                .GetUserByEmailOrLogin(email);
            if (userEntity == null)
            {
                return new ServiceStatus<bool>
                {
                    Status = Status.UNAUTHORIZED,
                    Message = _config["Application:ErrorMessages:2FA:Unauthorized"],
                    Result = false
                };
            }

            if (userEntity.IsEnabled2Fa)
            {
                return new ServiceStatus<bool>
                {
                    Status = Status.OTP_ALREADY_ACTIVE,
                    Message = _config["Application:ErrorMessages:2FA:AlreadyActive"],
                    Result = false
                };
            }

            var protectedSecred = userEntity.TotpSecret;
            if (protectedSecred == null)
            {
                return new ServiceStatus<bool>
                {
                    Status = Status.OTP_NOT_FOUND,
                    Message = _config["Application:ErrorMessages:2FA:OtpNotFound"],
                    Result = false
                };
            }

            var unprotectedSecret = _security.UnprotectTotpSecret(protectedSecred);
            bool isVerified = _security.VerifyTotp(
                unprotectedSecret,
                code,
                allowedWindow: 1);
            if (!isVerified)
            {
                return new ServiceStatus<bool>
                {
                    Status = Status.OTP_INVALID_CODE,
                    Message = _config["Application:ErrorMessages:2FA:InvalidCode"],
                    Result = false
                };
            }

            userEntity.IsEnabled2Fa = true;
            bool isUserUpdated = await _userAppService
                .UpdateUserDataAsync(userEntity);
            if (!isUserUpdated)
            {
                return new ServiceStatus<bool>
                {
                    Status = Status.ENTITY_FAILURE,
                    Message = _config["Application:ErrorMessages:Failure"],
                    Result = false
                };
            }

            return new ServiceStatus<bool>
            {
                Status = Status.SUCCESS,
                Result = true,
            };
        }

        public async Task<ServiceStatus<OtpAuthDto>> Entroll2FaAsync(HttpContext context)
        {
            var jwt = TokenHandler.GetTokenFromContext(context);
            if (jwt == null)
            {
                return new ServiceStatus<OtpAuthDto>
                {
                    Status = Status.NOT_FOUND,
                    Message = _config["Application:ErrorMessages:TokenNotExist"]
                };
            }

            var tokenHandler = new TokenHandler(_config);
            ClaimsPrincipal tokenPrincipals;
            try
            {
                tokenPrincipals = tokenHandler.GetTokenPrincipal(jwt);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return new ServiceStatus<OtpAuthDto>
                {
                    Status = Status.ENTITY_FAILURE,
                    Message = _config["Application:ErrorMessages:Failure"]
                };
            }

            var email = tokenPrincipals.Claims
                .Where(c => c.Type == ClaimTypes.Email)
                .Select(x => x.Value)
                .FirstOrDefault();
            var userId = tokenPrincipals.Claims
                .Where(c => c.Type == ClaimTypes.NameIdentifier)
                .Select(x => x.Value)
                .FirstOrDefault();

            if (email == null || userId == null)
            {
                return new ServiceStatus<OtpAuthDto>
                {
                    Status = Status.UNAUTHORIZED,
                    Message = _config["Application:ErrorMessages:Unauthorized"]
                };
            }

            var userEntity = await _userAppService
                .GetUserByEmailOrLogin(email);
            if (userEntity == null)
            {
                return new ServiceStatus<OtpAuthDto>
                {
                    Status = Status.UNAUTHORIZED,
                    Message = _config["Application:ErrorMessages:Unauthorized"]
                };
            }

            if (!userEntity.Id.ToString().Equals(userId))
            {
                return new ServiceStatus<OtpAuthDto>
                {
                    Status = Status.UNAUTHORIZED,
                    Message = _config["Application:ErrorMessages:Unauthorized"]
                };
            }

            var (bytes, base32) = _security.GenerateTotpSecret(10);
            var protectedSecret = _security.ProtectTotpSecret(base32);
            userEntity.TotpSecret = protectedSecret;

            bool isUserUpdated = await _userAppService
                .UpdateUserDataAsync(userEntity);
            if (!isUserUpdated)
            {
                return new ServiceStatus<OtpAuthDto>
                {
                    Status = Status.ENTITY_FAILURE,
                    Message = _config["Application:ErrorMessages:Failure"]
                };
            }

            var otpUri = _security.CreateOtpAuthUri(
                    _applicationName,
                    userEntity.Login,
                    base32);
            var png = _security.GenerateTotpQrCodePng(otpUri);

            var otpDto = new OtpAuthDto
            {
                Issuer = _applicationName,
                Secret = base32,
                OtpUri = otpUri,
                QrCode = Convert.ToBase64String(png)
            };

            return new ServiceStatus<OtpAuthDto>
            {
                Status = Status.SUCCESS,
                Result = otpDto
            };
        }
    }
}
