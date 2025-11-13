using BudgetTracker.Configurations.RequestConfig;
using BudgetTracker.Infrastructure.Authorization.Policies;
using BudgetTracker.Infrastructure.Requests.Utils;
using BudgetTracker.Infrastructure.Status;
using BudgetTracker.Models.Dtos.Auth;
using BudgetTracker.Models.ErrorModels;
using BudgetTracker.Services.AuthServices.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using System.ComponentModel.DataAnnotations;
using IAuthorizationService = BudgetTracker.Services.AuthServices.Interfaces.IAuthorizationService;

namespace BudgetTracker.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly ILogger<AuthController> _logger;
        private readonly IConfiguration _config;
        private readonly IAuthorizationService _authService;
        private readonly ITotpService _totpService;
        private readonly ErrorModelUtils _errorResponse;

        public AuthController(
            ILogger<AuthController> logger,
            IConfiguration config,
            IAuthorizationService authService,
            ITotpService totpService)
        {
            _config = config;
            _logger = logger;
            _authService = authService;
            _totpService = totpService;
            _errorResponse = new ErrorModelUtils();
        }

        /// <summary>
        /// When user has not enabled 2fa - returns access and refresh tokens.
        /// When user has enabled 2fa - returns 204 No Content.
        /// </summary>
        /// <param name="login">User credentials</param>
        [SwaggerResponse(200, "Ok", typeof(JwtDto))]
        [SwaggerResponse(204, "No Content")]
        [SwaggerResponse(400, "Bad Bequest", typeof(ResponseErrorModel))]
        [SwaggerResponse(401, "Unauthorized", typeof(ResponseErrorModel))]
        [SwaggerResponse(403, "Forbiden", typeof(ResponseErrorModel))]
        [HttpPost(ApiRoutesConfig.Auth.Login)]
        public async Task<IActionResult> Login(LoginDto login)
        {
            var service = await _authService
                .AuthenticateUserAsync(login);

            Status serviceStatus = service.Status;
            string? message = service.Message;

            _logger.LogInformation($"AuthService.AuthenticateUserAsync service status is {serviceStatus}");

            switch (serviceStatus)
            {
                case Status.AUTHENTICATED:
                    _authService.SetAuthorizationCookies(service.Result!, HttpContext);
                    return Ok(service.Result);

                case Status.SUCCESS_VERIFY_OTP:
                    return NoContent();

                case Status.EMAIL_NOT_CONFIRMED:
                    return BadRequest(_errorResponse
                        .Create400ErrorModel(
                            HttpContext.Request.Path,
                            message));

                case Status.UNAUTHORIZED:
                    return Unauthorized(_errorResponse
                        .Create401ErrorModel(
                            HttpContext.Request.Path,
                            message));

                case Status.SUSPENDED:
                    return StatusCode(
                        403,
                        _errorResponse.Create403ErrorModel(
                            HttpContext.Request.Path,
                            message));

                default:
                    return StatusCode(
                        512,
                        _errorResponse.Create512ErrorModel(
                            HttpContext.Request.Path,
                            message));
            }
        }

        /// <summary>
        /// Revocate Jwt present in cookies or headers
        /// </summary>
        [SwaggerResponse(204, "No Content")]
        [SwaggerResponse(400, "Bad Bequest", typeof(ResponseErrorModel))]
        [SwaggerResponse(403, "Forbiden", typeof(ResponseErrorModel))]
        [Authorize(Policy = AuthorizationPolicies.EmailVerified)]
        [HttpPost(ApiRoutesConfig.Auth.Logout)]
        public async Task<IActionResult> Logout()
        {
            var service = await _authService
                .RevocateTokenAsync(HttpContext);

            Status serviceStatus = service.Status;
            string? message = service.Message;

            _logger.LogInformation($"AuthService.RevocateTokenAsync service status is {serviceStatus}");

            switch (serviceStatus)
            {
                case Status.SUCCESS:
                    _authService.DeleteAuthorizationCookies(HttpContext);
                    return NoContent();

                case Status.NOT_FOUND:
                    return NotFound(_errorResponse
                        .Create404ErrorModel(
                            HttpContext.Request.Path,
                            message));

                default:
                    return StatusCode(
                        512,
                        _errorResponse.Create512ErrorModel(
                            HttpContext.Request.Path,
                            message));
            }
        }

        /// <summary>
        /// Refreshes user access token
        /// </summary>
        /// <param name="jwt">User access and refresh tokens</param>
        /// <returns>Returns access and refresh tokens</returns>
        [SwaggerResponse(200, "Ok", typeof(JwtDto))]
        [SwaggerResponse(400, "Bad Bequest", typeof(ResponseErrorModel))]
        [SwaggerResponse(401, "Unauthorized", typeof(ResponseErrorModel))]
        [SwaggerResponse(403, "Forbiden", typeof(ResponseErrorModel))]
        [SwaggerResponse(422, "Unprocessable Entity", typeof(ResponseErrorModel))]
        [Authorize(Policy = AuthorizationPolicies.EmailVerified)]
        [HttpPost(ApiRoutesConfig.Auth.Refresh)]
        public async Task<IActionResult> Refresh(JwtDto jwt)
        {
            ServiceStatus<JwtDto> serviceStatus;
            try
            {
                serviceStatus = await _authService
                    .RefreshUserTokensAsync(jwt);
            }
            catch (Exception ex)
            {
                _logger.LogError($"AuthService.RefreshUserTokensAsync returned exception: {ex}");
                return Unauthorized(_errorResponse
                    .Create401ErrorModel(
                        HttpContext.Request.Path,
                        _config["Application:ErrorMessages:BrokenToken"]));
            }

            _logger.LogInformation($"UserAppService.RefreshUserTokensAsync service status is {serviceStatus.Status}");

            if (serviceStatus.Status == Status.ENTITY_FAILURE)
            {
                return BadRequest(_errorResponse
                    .Create400ErrorModel(
                        HttpContext.Request.Path));
            }

            if (serviceStatus.Status == Status.INVALID_REFRESH_TOKEN ||
                serviceStatus.Status == Status.NOT_FOUND)
            {
                return Unauthorized(_errorResponse
                    .Create401ErrorModel(
                        HttpContext.Request.Path,
                        _config["Application:ErrorMessages:BrokenToken"]));
            }

            if (serviceStatus.Status == Status.FORBIDDEN)
            {
                return StatusCode(
                    403,
                    _errorResponse.Create403ErrorModel(
                        HttpContext.Request.Path,
                        serviceStatus.Message));
            }

            if (serviceStatus.Status != Status.AUTHENTICATED)
            {
                return StatusCode(
                    512,
                    _errorResponse.Create512ErrorModel(HttpContext.Request.Path));
            }

            _authService.SetAuthorizationCookies(serviceStatus.Result!, HttpContext);

            return Ok(serviceStatus.Result);
        }

        /// <summary>
        /// Initialize 2FA OTP. AccessToken is required to initialize process.
        /// </summary>
        [SwaggerResponse(200, "Ok", typeof(OtpAuthDto))]
        [SwaggerResponse(400, "Bad Request", typeof(ResponseErrorModel))]
        [SwaggerResponse(403, "Forbidden", typeof(ResponseErrorModel))]
        [Authorize(Policy = AuthorizationPolicies.EmailVerified)]
        [HttpPost(ApiRoutesConfig.Auth.Entroll2Fa)]
        public async Task<IActionResult> Entroll2Fa()
        {
            ServiceStatus<OtpAuthDto> serviceStatus;
            try
            {
                serviceStatus = await _totpService
                    .Entroll2FaAsync(HttpContext);
            }
            catch (Exception ex)
            {
                _logger.LogError($"TotpService.Entroll2FaAsync returned exception: {ex}");
                return Unauthorized(_errorResponse
                    .Create401ErrorModel(
                        HttpContext.Request.Path,
                        _config["Application:ErrorMessages:BrokenToken"]));
            }

            _logger.LogInformation($"TotpService.Entroll2FaAsync service status is {serviceStatus.Status}");

            if (serviceStatus.Status == Status.ENTITY_FAILURE)
            {
                return BadRequest(_errorResponse
                    .Create400ErrorModel(
                        HttpContext.Request.Path,
                         _config["Application:ErrorMessages:BrokenToken"]));
            }

            if (serviceStatus.Status == Status.UNAUTHORIZED)
            {
                return StatusCode(
                    403,
                    _errorResponse.Create403ErrorModel(
                        HttpContext.Request.Path,
                        _config["Application:ErrorMessages:2FA:Unauthorized"]));
            }

            if (serviceStatus.Status == Status.NOT_FOUND)
            {
                return NotFound(_errorResponse
                    .Create404ErrorModel(
                        HttpContext.Request.Path,
                        _config["Application:ErrorMessages:2FA:NotFound"]));
            }

            if (serviceStatus.Status != Status.SUCCESS)
            {
                return StatusCode(
                    512,
                    _errorResponse.Create512ErrorModel(HttpContext.Request.Path));
            }

            return Ok(serviceStatus.Result);
        }

        /// <summary>
        /// Enables 2FA OTP. AccesToken is required to finalize process.
        /// </summary>
        /// <param name="code">One Time Password code</param>
        [SwaggerResponse(204, "No Content")]
        [SwaggerResponse(400, "Bad Request", typeof(ResponseErrorModel))]
        [SwaggerResponse(401, "Unauthorized", typeof(ResponseErrorModel))]
        [SwaggerResponse(404, "Not Found", typeof(ResponseErrorModel))]
        [SwaggerResponse(422, "Unprocessable Entity", typeof(ResponseErrorModel))]
        [Authorize(Policy = AuthorizationPolicies.EmailVerified)]
        [HttpPost(ApiRoutesConfig.Auth.Enable2Fa)]
        public async Task<IActionResult> Enable2Fa(
            [Required(ErrorMessage = "Code is required.")]
            [RegularExpression("^[0-9]{6,6}$", ErrorMessage = "Code is invalid")]
            string code)
        {
            ServiceStatus<bool> serviceStatus;
            try
            {
                serviceStatus = await _totpService
                    .Enable2FaAsync(HttpContext, code);
            }
            catch (Exception ex)
            {
                _logger.LogError($"TotpService.Enable2FaAsync returned exception: {ex}");
                return Unauthorized(_errorResponse
                    .Create401ErrorModel(
                        HttpContext.Request.Path,
                        _config["Application:ErrorMessages:BrokenToken"]));
            }

            _logger.LogInformation($"TotpService.Enable2FaAsync service status is {serviceStatus.Status}");

            if (serviceStatus.Status == Status.OTP_INVALID_CODE ||
                serviceStatus.Status == Status.ENTITY_FAILURE ||
                serviceStatus.Status == Status.OTP_ALREADY_ACTIVE)
            {
                string message = "";
                switch (serviceStatus.Status)
                {
                    case Status.OTP_ALREADY_ACTIVE:
                        message = _config["Application:ErrorMessages:2FA:AlreadyActive"] ?? "";
                        break;

                    case Status.OTP_INVALID_CODE:
                        message = _config["Application:ErrorMessages:2FA:BadRequest"] ?? "";
                        break;
                }

                return BadRequest(_errorResponse
                    .Create400ErrorModel(
                        HttpContext.Request.Path,
                         message));
            }

            if (serviceStatus.Status == Status.OTP_NOT_FOUND)
            {
                return NotFound(_errorResponse
                    .Create404ErrorModel(
                        HttpContext.Request.Path,
                         _config["Application:ErrorMessages:2FA:OtpNotFound"]));
            }

            if (serviceStatus.Status == Status.NOT_FOUND)
            {
                return NotFound(_errorResponse
                    .Create404ErrorModel(
                        HttpContext.Request.Path,
                        _config["Application:ErrorMessages:2FA:NotFound"]));
            }

            if (serviceStatus.Status != Status.SUCCESS)
            {
                return StatusCode(
                    512,
                    _errorResponse.Create512ErrorModel(HttpContext.Request.Path));
            }

            return NoContent();
        }

        /// <summary>
        /// Disables 2FA OTP. AccesToken is required to finalize process.
        /// </summary>
        /// <param name="code">One Time Password code</param>
        [SwaggerResponse(204, "No Content")]
        [SwaggerResponse(400, "Bad Request", typeof(ResponseErrorModel))]
        [SwaggerResponse(401, "Unauthorized", typeof(ResponseErrorModel))]
        [SwaggerResponse(404, "Not Found", typeof(ResponseErrorModel))]
        [SwaggerResponse(422, "Unprocessable Entity", typeof(ResponseErrorModel))]
        [Authorize(Policy = AuthorizationPolicies.EmailVerified)]
        [HttpPost(ApiRoutesConfig.Auth.Disable2Fa)]
        public async Task<IActionResult> Disable2Fa(
            [Required(ErrorMessage = "Code is required.")]
            [RegularExpression("^[0-9]{6,6}$", ErrorMessage = "Code is invalid")]
            string code)
        {
            ServiceStatus<bool> serviceStatus;
            try
            {
                serviceStatus = await _totpService
                    .Disable2FaAsync(HttpContext, code);
            }
            catch (Exception ex)
            {
                _logger.LogError($"TotpService.Disable2FaAsync returned exception: {ex}");
                return Unauthorized(_errorResponse
                    .Create401ErrorModel(
                        HttpContext.Request.Path,
                        _config["Application:ErrorMessages:BrokenToken"]));
            }

            _logger.LogInformation($"TotpService.Disable2FaAsync service status is {serviceStatus.Status}");

            if (serviceStatus.Status == Status.OTP_INVALID_CODE ||
                serviceStatus.Status == Status.ENTITY_FAILURE ||
                serviceStatus.Status == Status.OTP_ALREADY_DISABLED)
            {
                string message = "";
                switch (serviceStatus.Status)
                {
                    case Status.OTP_ALREADY_DISABLED:
                        message = _config["Application:ErrorMessages:2FA:AlreadyDisabled"] ?? "";
                        break;

                    case Status.OTP_INVALID_CODE:
                        message = _config["Application:ErrorMessages:2FA:BadRequest"] ?? "";
                        break;
                }

                return BadRequest(_errorResponse
                    .Create400ErrorModel(
                        HttpContext.Request.Path,
                         message));
            }

            if (serviceStatus.Status == Status.OTP_NOT_FOUND)
            {
                return NotFound(_errorResponse
                    .Create404ErrorModel(
                        HttpContext.Request.Path,
                         _config["Application:ErrorMessages:2FA:OtpNotFound"]));
            }

            if (serviceStatus.Status == Status.NOT_FOUND)
            {
                return NotFound(_errorResponse
                    .Create404ErrorModel(
                        HttpContext.Request.Path,
                        _config["Application:ErrorMessages:2FA:NotFound"]));
            }

            if (serviceStatus.Status != Status.SUCCESS)
            {
                return StatusCode(
                    512,
                    _errorResponse.Create512ErrorModel(HttpContext.Request.Path));
            }

            return NoContent();
        }

        /// <summary>
        /// When user has enabled 2fa - returns access and refresh tokens.
        /// </summary>
        /// <param name="verify">User credentials</param>
        [SwaggerResponse(200, "Ok", typeof(JwtDto))]
        [SwaggerResponse(204, "No Content")]
        [SwaggerResponse(400, "Bad Bequest", typeof(ResponseErrorModel))]
        [SwaggerResponse(401, "Unauthorized", typeof(ResponseErrorModel))]
        [SwaggerResponse(422, "Unprocessable Entity", typeof(ResponseErrorModel))]
        [HttpPost(ApiRoutesConfig.Auth.VerifyOtp)]
        public async Task<IActionResult> VerifyOneTimePassword(VerifyDto verify)
        {
            var serviceStatus = await _authService
                .VerifyOtpAsync(verify);

            _logger.LogInformation($"AuthService.VerifyOtp service status is {serviceStatus.Status}");

            if (serviceStatus.Status == Status.ENTITY_FAILURE ||
                serviceStatus.Status == Status.OTP_INVALID_CODE)
            {
                string message = serviceStatus.Status == Status.OTP_INVALID_CODE ?
                    _config["Application:ErrorMessages:2FA:BadRequest"] ?? string.Empty :
                    _config["Application:ErrorMessages:2FA:OtpNotFound"] ?? string.Empty;

                return BadRequest(_errorResponse
                    .Create400ErrorModel(
                        HttpContext.Request.Path,
                        message));
            }

            if (serviceStatus.Status == Status.NOT_FOUND)
            {
                return Unauthorized(_errorResponse
                    .Create401ErrorModel(
                        HttpContext.Request.Path));
            }

            if (serviceStatus.Status != Status.AUTHENTICATED)
            {
                return StatusCode(
                        512,
                        _errorResponse.Create512ErrorModel(HttpContext.Request.Path));
            }

            _authService.SetAuthorizationCookies(serviceStatus.Result!, HttpContext);
            return Ok(serviceStatus.Result);
        }

        /// <summary>
        /// Returns if user is authorized or not
        /// </summary>
        [SwaggerResponse(204, "No Content")]
        [SwaggerResponse(401, "Unauthorized", typeof(ResponseErrorModel))]
        [Authorize(Policy = AuthorizationPolicies.EmailVerified)]
        [HttpGet(ApiRoutesConfig.Auth.Me)]
        public IActionResult GetLoginStatus()
        {
            return NoContent();
        }
    }
}
