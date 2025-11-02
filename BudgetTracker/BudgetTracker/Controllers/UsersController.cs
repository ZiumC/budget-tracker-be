using BudgetTracker.Configurations.RequestConfig;
using BudgetTracker.Infrastructure.Requests.Utils;
using BudgetTracker.Infrastructure.Status;
using BudgetTracker.Models.Dtos.Auth;
using BudgetTracker.Models.Dtos.User;
using BudgetTracker.Models.ErrorModels;
using BudgetTracker.Services.AppServices.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace BudgetTracker.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly ErrorModelUtils _errorResponse;
        private readonly IUserAppService _userAppService;
        private readonly IConfiguration _config;
        private readonly ILogger _logger;

        public UsersController(
            IConfiguration config,
            IUserAppService userAppService,
            ILogger<UsersController> logger)
        {
            _errorResponse = new ErrorModelUtils();
            _userAppService = userAppService;
            _config = config;
            _logger = logger;
        }

        /// <summary>
        /// Registers user to system.
        /// </summary>
        /// <param name="register">User creditionals</param>
        [SwaggerResponse(204, "No Content")]
        [SwaggerResponse(400, "Bad Bequest", typeof(ResponseErrorModel))]
        [SwaggerResponse(409, "Conflict", typeof(ResponseErrorModel))]
        [HttpPost(ApiRoutesConfig.User.Register)]
        public async Task<IActionResult> RegisterUserAccount(RegisterUserDto register)
        {
            var serviceStatus = await _userAppService
                .RegisterUserAccountAsync(register);

            if (serviceStatus.Status == Status.CONFLICT)
            {
                return Conflict(_errorResponse.Create409ErrorModel(
                    HttpContext.Request.Path,
                    _config["Application:ErrorMessages:Conflict"]));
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
        /// Confirms user email using challange code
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
                return BadRequest(_errorResponse.Create400ErrorModel(
                    HttpContext.Request.Path,
                    _config["Application:ErrorMessages:InvalidCode"]));
            }

            if (serviceStatus.Status == Status.NOT_FOUND)
            {
                return NotFound(_errorResponse.Create404ErrorModel(
                    HttpContext.Request.Path,
                    _config["Application:ErrorMessages:ChallangeEmailNotExist"]));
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
        /// Resends user challange code.
        /// </summary>
        [SwaggerResponse(204, "No Content")]
        [SwaggerResponse(400, "Bad Bequest", typeof(ResponseErrorModel))]
        [SwaggerResponse(404, "Not Found", typeof(ResponseErrorModel))]
        [SwaggerResponse(410, "Gone", typeof(ResponseErrorModel))]
        [HttpPost(ApiRoutesConfig.User.Resend)]
        public async Task<IActionResult> ResendUserCode()
        {
            var serviceStatus = await _userAppService
                .RegenerateCodeAsync(HttpContext);

            _logger.LogInformation($"UserAppService.RegenerateCode status is {serviceStatus.Status}");

            if (serviceStatus.Status == Status.NOT_EXPIRED ||
                serviceStatus.Status == Status.VALIDATION_FAILURE)
            {
                return BadRequest(
                    _errorResponse.Create400ErrorModel(
                    HttpContext.Request.Path,
                    _config["Application:ErrorMessages:NotExpiredOrConfirmed"]));
            }

            if (serviceStatus.Status == Status.NOT_FOUND)
            {
                return NotFound(
                    _errorResponse.Create404ErrorModel(
                    HttpContext.Request.Path,
                    _config["Application:ErrorMessages:ChallangeEmailNotExist"]));
            }


            if (serviceStatus.Status != Status.SUCCESS)
            {
                return StatusCode(
                    512,
                    _errorResponse.Create512ErrorModel(HttpContext.Request.Path));
            }

            return NoContent();
        }

        [HttpPost(ApiRoutesConfig.Auth.PasswordReset)]
        public async Task<IActionResult> ResetPassword(ResetPasswordDto resetPassword)
        {
            var serviceStatus = await _userAppService
                .ResetPasswordAsync(resetPassword);

            return Ok();
        }
    }
}
