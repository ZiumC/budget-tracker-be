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
using System.ComponentModel.DataAnnotations;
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
        private readonly ILogger _logger;

        public UsersController(
            IUserAppService userAppService,
            IAuthorizationService authService,
            ILogger<UsersController> logger)
        {
            _errorResponse = new ErrorModelUtils();
            _userAppService = userAppService;
            _authService = authService;
            _logger = logger;
        }

        /// <summary>
        /// Initialize user requstration account
        /// </summary>
        /// <param name="register">User creditionals</param>
        [SwaggerResponse(204, "No Content")]
        [SwaggerResponse(409, "Conflict", typeof(ResponseErrorModel))]
        [HttpPost(ApiRoutesConfig.User.RegistrationInitialize)]
        public async Task<IActionResult> RegistrationInitialize(RegisterUserDto register)
        {
            var service = await _userAppService
                .InitializeUserRegistrationAsync(register);

            Status serviceStatus = service.Status;
            string? message = service.Message;

            _logger.LogInformation($"UserAppService.RegisterUserAccountAsync status is {serviceStatus}");

            switch (serviceStatus)
            {
                case Status.SUCCESS:
                    return NoContent();

                case Status.CONFLICT:
                    return Conflict(_errorResponse.Create409ErrorModel(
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
        /// Confirms user registration using code
        /// </summary>
        /// <param name="challangeEmail">User email and code</param>
        [SwaggerResponse(204, "No Content")]
        [SwaggerResponse(400, "Bad Request", typeof(ResponseErrorModel))]
        [SwaggerResponse(404, "Not Found", typeof(ResponseErrorModel))]
        [SwaggerResponse(410, "Gone", typeof(ResponseErrorModel))]
        [HttpPost(ApiRoutesConfig.User.RegistrationConfirm)]
        public async Task<IActionResult> RegistrationConfirm(ChallangeEmailDto challangeEmail)
        {
            var service = await _userAppService
                .CompleteUserRegistrationAsync(challangeEmail);

            Status serviceStatus = service.Status;
            string? message = service.Message;

            _logger.LogInformation($"UserAppService.ConfirmUserEmailAsync status is {serviceStatus}");

            switch (serviceStatus)
            {
                case Status.SUCCESS:
                    return NoContent();

                case Status.EMAIL_NOT_CONFIRMED:
                    return BadRequest(_errorResponse.Create400ErrorModel(
                        HttpContext.Request.Path,
                        message));

                case Status.INVALID_OPERATION:
                    return BadRequest(_errorResponse.Create400ErrorModel(
                        HttpContext.Request.Path,
                        message));

                case Status.NOT_FOUND:
                    return NotFound(_errorResponse.Create404ErrorModel(
                        HttpContext.Request.Path,
                        message));

                case Status.EXPIRED:
                    return StatusCode(
                        410,
                        _errorResponse.Create410ErrorModel(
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
        /// Resends email with user code 
        /// </summary>
        /// <param name="email">User email to resend code</param>
        [SwaggerResponse(204, "No Content")]
        [SwaggerResponse(400, "Bad Bequest", typeof(ResponseErrorModel))]
        [SwaggerResponse(404, "Not Found", typeof(ResponseErrorModel))]
        [HttpPost(ApiRoutesConfig.User.EmailCodeResend)]
        public async Task<IActionResult> ResendEmailCode(
            [Required(ErrorMessage = "Field is required.")]
            [MinLength(3, ErrorMessage = "Minimum length is {1}.")]
            [MaxLength(150, ErrorMessage = "Maximum length is {1}.")]
            [RegularExpression("^([\\w\\-\\.]+)@((\\[[0-9]{1,3}\\.[0-9]{1,3}\\.[0-9]{1,3}\\.)|(([\\w-]+\\.)+))([a-zA-Z]{2,4}|[0-9]{1,3})(\\]?)$", ErrorMessage = "Provided email is invalid")]
            string email)
        {
            var service = await _userAppService
                .ResendEmailCodeAsync(email);

            Status serviceStatus = service.Status;
            string? message = service.Message;

            _logger.LogInformation($"UserAppService.ResendEmailCodeAsync status is {serviceStatus}");

            switch (serviceStatus)
            {
                case Status.SUCCESS:
                    return NoContent();

                case Status.LOCKED:
                    return BadRequest(
                        _errorResponse.Create400ErrorModel(
                        HttpContext.Request.Path,
                        message));

                case Status.VALIDATION_FAILURE:
                    return BadRequest(
                        _errorResponse.Create400ErrorModel(
                        HttpContext.Request.Path,
                        message));

                case Status.NOT_FOUND:
                    return NotFound(
                        _errorResponse.Create404ErrorModel(
                            HttpContext.Request.Path,
                            message));

                case Status.EXPIRED:
                    return StatusCode(
                        410,
                        _errorResponse.Create410ErrorModel(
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
        /// Initialize user email change
        /// </summary>
        /// <param name="changeEmail">New email and password</param>
        [SwaggerResponse(204, "No Content")]
        [SwaggerResponse(400, "Bad Bequest", typeof(ResponseErrorModel))]
        [SwaggerResponse(401, "Unauthorized", typeof(ResponseErrorModel))]
        [SwaggerResponse(404, "Not Found", typeof(ResponseErrorModel))]
        [Authorize(Policy = AuthorizationPolicies.EmailVerified)]
        [HttpPost(ApiRoutesConfig.User.EmailChangeInitialize)]
        public async Task<IActionResult> InitializeChangeEmail(ChangeUserEmailDto changeEmail)
        {
            var service = await _userAppService
                .InitializeUserEmailChangeAsync(
                    changeEmail,
                    HttpContext);

            Status serviceStatus = service.Status;
            string? message = service.Message;

            switch (serviceStatus)
            {
                case Status.SUCCESS:
                    return NoContent();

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
        /// Confirms user email using code.
        /// </summary>
        /// <param name="code">9 digit code</param>
        [SwaggerResponse(204, "No Content")]
        [SwaggerResponse(400, "Bad Bequest", typeof(ResponseErrorModel))]
        [SwaggerResponse(401, "Unauthorized", typeof(ResponseErrorModel))]
        [SwaggerResponse(404, "Not Found", typeof(ResponseErrorModel))]
        [SwaggerResponse(410, "Gone", typeof(ResponseErrorModel))]
        [Authorize(Policy = AuthorizationPolicies.EmailVerified)]
        [HttpPost(ApiRoutesConfig.User.EmailChangeConfirm)]
        public async Task<IActionResult> ConfirmEmailChange(
            [Required]
            [MinLength(9, ErrorMessage = "Minimum length is {1}.")]
            [MaxLength(9, ErrorMessage = "Maximum length is {1}.")]
            [RegularExpression("^[0-9]+$", ErrorMessage = "Provided code is invalid")]
            string code)
        {
            var service = await _userAppService
                .CompleteUserEmailChangeAsync(
                    code,
                    HttpContext);

            Status serviceStatus = service.Status;
            string? message = service.Message;

            switch (serviceStatus)
            {
                case Status.SUCCESS:
                    return NoContent();

                case Status.INVALID_OPERATION:
                    return BadRequest(_errorResponse
                        .Create400ErrorModel(
                            HttpContext.Request.Path,
                            message));

                case Status.EMAIL_NOT_CONFIRMED:
                    return BadRequest(_errorResponse
                        .Create400ErrorModel(
                            HttpContext.Request.Path,
                            message));

                case Status.SUSPENDED:
                    return Unauthorized(_errorResponse
                        .Create401ErrorModel(
                            HttpContext.Request.Path,
                            message));

                case Status.UNAUTHORIZED:
                    return Unauthorized(_errorResponse
                        .Create401ErrorModel(
                            HttpContext.Request.Path,
                            message));

                case Status.NOT_FOUND:
                    return NotFound(_errorResponse
                        .Create404ErrorModel(
                            HttpContext.Request.Path,
                            message));

                case Status.EXPIRED:
                    return StatusCode(
                        410,
                        _errorResponse.Create410ErrorModel(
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
        /// Initialize user password change
        /// </summary>
        /// <param name="resetPassword">User login and email</param>
        [SwaggerResponse(204, "No Content")]
        [SwaggerResponse(400, "Bad Bequest", typeof(ResponseErrorModel))]
        [SwaggerResponse(401, "Unauthorized", typeof(ResponseErrorModel))]
        [SwaggerResponse(403, "Forbiden", typeof(ResponseErrorModel))]
        [HttpPost(ApiRoutesConfig.User.PasswordResetInitialize)]
        public async Task<IActionResult> ResetPassword(ResetPasswordDto resetPassword)
        {
            var service = await _userAppService
                .InitializeResetUserPasswordAsync(resetPassword);

            Status serviceStatus = service.Status;
            string? message = service.Message;

            _logger.LogInformation($"AuthService.ResetPasswordAsync service status is {serviceStatus}");

            switch (serviceStatus)
            {
                case Status.SUCCESS:
                    _authService.DeleteAuthorizationCookies(HttpContext);
                    return NoContent();


                case Status.CONFLICT:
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
            };
        }

        /// <summary>
        /// Confirms user new password using user creditionals
        /// </summary>
        /// <param name="email">User email</param>
        /// <param name="challengePassword">Challenge password from email</param>
        [SwaggerResponse(204, "No Content")]
        [SwaggerResponse(401, "Unauthorized", typeof(ResponseErrorModel))]
        [SwaggerResponse(404, "Not Found", typeof(ResponseErrorModel))]
        [SwaggerResponse(410, "Gone", typeof(ResponseErrorModel))]
        [HttpPost(ApiRoutesConfig.User.PasswordResetComplete)]
        public async Task<IActionResult> ConfirmResetPassword(
            [Required]
            [MinLength(3, ErrorMessage = "Minimum length is {1}.")]
            [MaxLength(150, ErrorMessage = "Maximum length is {1}.")]
            [RegularExpression("^([\\w\\-\\.]+)@((\\[[0-9]{1,3}\\.[0-9]{1,3}\\.[0-9]{1,3}\\.)|(([\\w-]+\\.)+))([a-zA-Z]{2,4}|[0-9]{1,3})(\\]?)$", ErrorMessage = "Provided email is invalid")]
            string email,
            [Required]
            [MinLength(10, ErrorMessage = "Minimum length is {1}.")]
            [MaxLength(15, ErrorMessage = "Maximum length is {1}.")]
            string challengePassword)
        {
            var service = await _userAppService
                .CompleteResetUserPasswordAsync(email, challengePassword);

            Status serviceStatus = service.Status;
            string? message = service.Message;

            _logger.LogInformation($"AuthorizationService.SetPasswordAsync service status is {serviceStatus}");

            switch (serviceStatus)
            {
                case Status.SUCCESS:
                    return NoContent();

                case Status.PASS_NOT_CONFIRMED:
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
                        _errorResponse
                            .Create403ErrorModel(
                                HttpContext.Request.Path,
                                message));

                case Status.NOT_FOUND:
                    return NotFound(_errorResponse
                        .Create404ErrorModel(
                            HttpContext.Request.Path,
                            message));

                case Status.EXPIRED:
                    return StatusCode(
                        410,
                        _errorResponse.Create410ErrorModel(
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
                case Status.SUCCESS:
                    return NoContent();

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
                case Status.SUCCESS:
                    return Ok(service.Result);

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
    }
}
