using BudgetTracker.Configurations.RequestConfig;
using BudgetTracker.Infrastructure.Authorization.Policies;
using BudgetTracker.Infrastructure.Requests.Utils;
using BudgetTracker.Infrastructure.Status;
using BudgetTracker.Models.Dtos.Auth;
using BudgetTracker.Models.Dtos.User;
using BudgetTracker.Models.ErrorModels;
using BudgetTracker.Services.AppServices.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using IAuthorizationService = BudgetTracker.Services.AuthServices.Interfaces.IAuthorizationService;

namespace BudgetTracker.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly ErrorModelUtils _errorResponse;
        private readonly IUserAppService _userAppService;
        private readonly IAuthorizationService _authService;
        private readonly IConfiguration _config;
        private readonly ILogger _logger;

        public UsersController(
            IConfiguration config,
            IUserAppService userAppService,
            IAuthorizationService authService,
            ILogger<UsersController> logger)
        {
            _errorResponse = new ErrorModelUtils();
            _userAppService = userAppService;
            _authService = authService;
            _config = config;
            _logger = logger;
        }

        /// <summary>
        /// Register user account.
        /// </summary>
        /// <param name="register">User creditionals</param>
        [SwaggerResponse(204, "No Content")]
        [SwaggerResponse(400, "Bad Bequest", typeof(ResponseErrorModel))]
        [SwaggerResponse(409, "Conflict", typeof(ResponseErrorModel))]
        [HttpPost(ApiRoutesConfig.User.Register)]
        public async Task<IActionResult> RegisterUserAccount(RegisterUserDto register)
        {
            var service = await _userAppService
                .RegisterUserAccountAsync(register);

            Status serviceStatus = service.Status;
            string? message = service.Message;

            switch (serviceStatus)
            {
                case Status.CONFLICT:
                    return Conflict(_errorResponse.Create409ErrorModel(
                        HttpContext.Request.Path,
                        message));

                case Status.SUCCESS:
                    return NoContent();

                default:
                    return StatusCode(
                        512,
                        _errorResponse.Create512ErrorModel(
                            HttpContext.Request.Path,
                            message));
            }
        }

        /// <summary>
        /// Confirm user email using code or generate and send new code
        /// </summary>
        /// <param name="challangeEmail"></param>
        /// <returns></returns>
        [SwaggerResponse(204, "No Content")]
        [SwaggerResponse(400, "Bad Bequest", typeof(ResponseErrorModel))]
        [SwaggerResponse(404, "Not Found", typeof(ResponseErrorModel))]
        [SwaggerResponse(410, "Gone", typeof(ResponseErrorModel))]
        [SwaggerResponse(422, "Uncprocessable Entity", typeof(ResponseErrorModel))]
        [HttpPost(ApiRoutesConfig.User.Confirm)]
        public async Task<IActionResult> ConfirmUserEmail(ChallangeEmailDto challangeEmail)
        {
            var serviceStatus = await _userAppService
                .ConfirmUserEmailAsync(
                    challangeEmail,
                    HttpContext);

            _logger.LogInformation($"UserAppService.ConfirmUserEmail status is {serviceStatus.Status}");

            if (serviceStatus.Status == Status.ENTITY_FAILURE ||
                serviceStatus.Status == Status.EMAIL_NOT_CONFIRMED)
            {
                string? message = "";
                switch (serviceStatus.Status)
                {
                    case Status.ENTITY_FAILURE:
                        message = _config["Application:ErrorMessages:ChallangeEmail:BadRequest"] ?? string.Empty;
                        break;
                    case Status.EMAIL_NOT_CONFIRMED:
                        message = _config["Application:ErrorMessages:ChallangeEmail:Unauthorized"] ?? string.Empty;
                        break;
                }

                return BadRequest(_errorResponse.Create400ErrorModel(
                    HttpContext.Request.Path,
                    message));
            }

            if (serviceStatus.Status == Status.NOT_FOUND)
            {
                return NotFound(_errorResponse.Create404ErrorModel(
                    HttpContext.Request.Path,
                    _config["Application:ErrorMessages:ChallangeEmail:NotFound"]));
            }

            if (serviceStatus.Status == Status.EXPIRED)
            {
                return StatusCode(
                    410,
                    _errorResponse.Create410ErrorModel(HttpContext.Request.Path));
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
        /// Send user code. 
        /// </summary>
        [SwaggerResponse(204, "No Content")]
        [SwaggerResponse(400, "Bad Bequest", typeof(ResponseErrorModel))]
        [SwaggerResponse(404, "Not Found", typeof(ResponseErrorModel))]
        [HttpPost(ApiRoutesConfig.User.Resend)]
        public async Task<IActionResult> ResendUserCode()
        {
            var serviceStatus = await _userAppService
                .ResendEmailCodeAsync(HttpContext);

            _logger.LogInformation($"UserAppService.RegenerateEmailCodeAsync status is {serviceStatus.Status}");

            if (serviceStatus.Status == Status.ENTITY_FAILURE ||
                serviceStatus.Status == Status.LOCKED)
            {
                string? message = serviceStatus.Status == Status.ENTITY_FAILURE ?
                    _config["Application:ErrorMessages:ChallangeEmail:BadRequest"] ?? string.Empty :
                    serviceStatus.Message ?? string.Empty;

                return BadRequest(
                    _errorResponse.Create400ErrorModel(
                    HttpContext.Request.Path,
                    message));
            }

            if (serviceStatus.Status == Status.NOT_FOUND)
            {
                return NotFound(
                    _errorResponse.Create404ErrorModel(
                    HttpContext.Request.Path,
                    _config["Application:ErrorMessages:ChallangeEmail:NotFound"]));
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
        /// Resets user password and creates temporaty password.
        /// </summary>
        /// <param name="resetPassword">User login and email</param>
        [SwaggerResponse(204, "No Content")]
        [SwaggerResponse(400, "Bad Bequest", typeof(ResponseErrorModel))]
        [SwaggerResponse(401, "Unauthorized", typeof(ResponseErrorModel))]
        [SwaggerResponse(422, "Unprocessable Entity", typeof(ResponseErrorModel))]
        [HttpPost(ApiRoutesConfig.User.PasswordReset)]
        public async Task<IActionResult> ResetPassword(ResetPasswordDto resetPassword)
        {
            var serviceStatus = await _userAppService
                .ResetPasswordAsync(resetPassword);

            _logger.LogInformation($"AuthService.ResetPasswordAsync service status is {serviceStatus.Status}");

            if (serviceStatus.Status == Status.ENTITY_FAILURE ||
                serviceStatus.Status == Status.CONFLICT)
            {
                string message = serviceStatus.Status == Status.CONFLICT ?
                    _config["Application:ErrorMessages:ChallangePassword:Conflict"] ?? string.Empty : "";

                return BadRequest(_errorResponse
                    .Create400ErrorModel(
                        HttpContext.Request.Path,
                        message));
            }

            if (serviceStatus.Status == Status.NOT_FOUND)
            {
                return NotFound(_errorResponse
                    .Create404ErrorModel(
                        HttpContext.Request.Path,
                        _config["Application:ErrorMessages:ChallangePassword:NotFound"]));
            }

            if (serviceStatus.Status == Status.UNAUTHORIZED ||
                serviceStatus.Status == Status.SUSPENDED)
            {
                string? message = serviceStatus.Status == Status.SUSPENDED ?
                    message = serviceStatus.Message :
                    _config["Application:ErrorMessages:Unauthorized"] ?? string.Empty;

                return Unauthorized(_errorResponse
                    .Create401ErrorModel(
                        HttpContext.Request.Path,
                        message));
            }

            if (serviceStatus.Status != Status.SUCCESS)
            {
                return StatusCode(
                    512,
                    _errorResponse.Create512ErrorModel(HttpContext.Request.Path));
            }

            _authService.DeleteAuthorizationCookies(HttpContext);

            return NoContent();
        }

        /// <summary>
        /// Set user password.
        /// </summary>
        /// <param name="password">New user password creditionals</param>
        [SwaggerResponse(204, "No Content")]
        [SwaggerResponse(401, "Unauthorized", typeof(ResponseErrorModel))]
        [SwaggerResponse(410, "Gone", typeof(ResponseErrorModel))]
        [SwaggerResponse(422, "Unprocessable Entity", typeof(ResponseErrorModel))]
        [HttpPost(ApiRoutesConfig.User.PasswordSet)]
        public async Task<IActionResult> SetNewPassword(SetPasswordDto password)
        {
            var serviceStatus = await _userAppService
                .SetPasswordAsync(password);

            _logger.LogInformation($"AuthorizationService.SetPasswordAsync service status is {serviceStatus.Status}");

            if (serviceStatus.Status == Status.UNAUTHORIZED)
            {
                _logger.LogInformation($"Message is {serviceStatus.Message}");
                return Unauthorized(_errorResponse
                    .Create401ErrorModel(
                        HttpContext.Request.Path,
                        _config["Application:ErrorMessages:ChallangePassword:Unauthorized"]));
            }

            if (serviceStatus.Status == Status.NOT_FOUND)
            {
                _logger.LogInformation($"Message is {serviceStatus.Message}");
                return NotFound(_errorResponse
                    .Create404ErrorModel(
                        HttpContext.Request.Path,
                        _config["Application:ErrorMessages:ChallangePassword:NotFound"]));
            }

            if (serviceStatus.Status == Status.EXPIRED)
            {
                return StatusCode(
                    410,
                    _errorResponse
                    .Create410ErrorModel(
                        HttpContext.Request.Path,
                        _config["Application:ErrorMessages:ChallangePassword:Expired"]));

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
        /// Change user password.
        /// </summary>
        /// <param name="changePassword">User current password and new one</param>
        [SwaggerResponse(204, "No Content")]
        [SwaggerResponse(400, "Bad Request", typeof(ResponseErrorModel))]
        [SwaggerResponse(401, "Unauthorized", typeof(ResponseErrorModel))]
        [SwaggerResponse(403, "Forbiden", typeof(ResponseErrorModel))]
        [SwaggerResponse(404, "Not Found", typeof(ResponseErrorModel))]
        [SwaggerResponse(422, "Unprocessable Entity", typeof(ResponseErrorModel))]
        [Authorize(Policy = AuthorizationPolicies.EmailVerified)]
        [HttpPost(ApiRoutesConfig.User.PasswordChange)]
        public async Task<IActionResult> ChangeUserPassword(ChangeUserPasswordDto changePassword)
        {
            var service = await _userAppService
                .ChangePasswordAsync(changePassword, HttpContext);

            Status serviceStatus = service.Status;
            string? message = service.Message;

            switch (serviceStatus)
            {
                case Status.VALIDATION_FAILURE:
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

                case Status.NOT_FOUND:
                    return NotFound(_errorResponse
                        .Create404ErrorModel(
                            HttpContext.Request.Path,
                            message));

                case Status.SUCCESS:
                    return NoContent();

                default:
                    return StatusCode(
                        512,
                        _errorResponse.Create512ErrorModel(
                            HttpContext.Request.Path,
                            message));
            }
        }

        /// <summary>
        /// Return user details.
        /// </summary>
        [SwaggerResponse(200, "Ok", typeof(GetUserDto))]
        [SwaggerResponse(404, "Not Found", typeof(ResponseErrorModel))]
        [Authorize(Policy = AuthorizationPolicies.EmailVerified)]
        [HttpGet(ApiRoutesConfig.User.Profile)]
        public async Task<IActionResult> FetchUserProfile()
        {
            var service = await _userAppService
                .GetUserProfileAsync(HttpContext);

            Status serviceStatus = service.Status;
            string? message = service.Message;

            switch (serviceStatus)
            {
                case Status.NOT_FOUND:
                    return NotFound(_errorResponse
                        .Create404ErrorModel(
                            HttpContext.Request.Path,
                            message));

                case Status.SUCCESS:
                    return Ok(service.Result);

                default:
                    return StatusCode(
                        512,
                        _errorResponse.Create512ErrorModel(
                            HttpContext.Request.Path,
                            message));
            }
        }
    }
}
