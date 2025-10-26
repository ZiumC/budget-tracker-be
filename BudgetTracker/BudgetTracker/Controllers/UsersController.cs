using BudgetTracker.Configurations.RequestConfig;
using BudgetTracker.Infrastructure.Requests.Utils;
using BudgetTracker.Infrastructure.Status;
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
        private readonly ILogger<UsersController> _logger;
        private readonly IConfiguration _config;
        private readonly IUserAppService _userAppService;
        private readonly ErrorModelUtils _errorResponse;

        public UsersController(
            ILogger<UsersController> logger,
            IConfiguration config,
            IUserAppService userAppService)
        {
            _config = config;
            _logger = logger;
            _userAppService = userAppService;
            _errorResponse = new ErrorModelUtils();
        }

        [HttpPost(ApiRoutesConfig.User.Register)]
        public async Task<IActionResult> Register(RegisterDto register)
        {

            return Ok();
        }

        /// <summary>
        /// Logins user to system and returns Jwt
        /// </summary>
        /// <param name="login">User creditional</param>
        /// <returns>Jwt and refresh token</returns>
        [SwaggerResponse(200, "Ok", typeof(JwtDto))]
        [SwaggerResponse(400, "Bad Bequest", typeof(ResponseErrorModel))]
        [SwaggerResponse(401, "Unauthorized", typeof(ResponseErrorModel))]
        [SwaggerResponse(403, "Forbiden", typeof(ResponseErrorModel))]
        [SwaggerResponse(422, "Bad Bequest", typeof(ResponseErrorModel))]
        [HttpPost(ApiRoutesConfig.User.Login)]
        public async Task<IActionResult> Login(LoginDto login)
        {
            var serviceStatus = await _userAppService
                .AuthenticateUserAsync(login);

            _logger.LogInformation($"UserAppService.AuthenticateUserAsync service status is {serviceStatus.Status}");

            if (serviceStatus.Status == Status.UNAUTHENTICATED ||
                serviceStatus.Status == Status.NOT_FOUND ||
                serviceStatus.Status == Status.EMAIL_NOT_CONFIRMED)
            {
                return Unauthorized(_errorResponse
                    .Create401ErrorModel(
                        HttpContext.Request.Path,
                        _config["Application:ErrorMessages:Unauthorized"]));
            }

            if (serviceStatus.Status == Status.FORBIDDEN)
            {
                string message = $"{_config["Application:ErrorMessages:Suspended"]} to {DateTime.Now.ToString()}";
                return StatusCode(
                    403,
                    _errorResponse.Create403ErrorModel(
                        HttpContext.Request.Path,
                        message));
            }

            if (serviceStatus.Status != Status.AUTHENTICATED)
            {
                return StatusCode(
                    512,
                    _errorResponse.Create512ErrorModel(HttpContext.Request.Path));
            }

            return Ok(serviceStatus.Result);
        }
    }
}
