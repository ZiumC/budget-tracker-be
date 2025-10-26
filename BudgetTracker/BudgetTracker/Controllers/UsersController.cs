using BudgetTracker.Infrastructure.Requests.Utils;
using BudgetTracker.Infrastructure.Status;
using BudgetTracker.Models.Dtos.User;
using BudgetTracker.Services.AppServices.Interfaces;
using BudgetTracker.Services.AuthServices.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BudgetTracker.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly ILogger<UsersController> _logger;
        private readonly IConfiguration _config;
        private readonly IUserAppService _userAppService;
        private readonly ITokenAuthService _tokenAuthService;
        private readonly ErrorModelUtils _errorResponse;

        public UsersController(
            ILogger<UsersController> logger,
            IConfiguration config,
            IUserAppService userAppService,
            ITokenAuthService tokenAuthService)
        {
            _config = config;
            _logger = logger;
            _tokenAuthService = tokenAuthService;
            _userAppService = userAppService;
            _errorResponse = new ErrorModelUtils();
        }

        [HttpPost("register")]
        [Authorize]
        public async Task<IActionResult> Register(RegisterDto register)
        {

            return Ok();
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto login)
        {
            var serviceStatus = await _userAppService
                .AuthenticateUserAsync(login);

            _logger.LogInformation($"Service status '{serviceStatus.Status}'");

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

            var accessToken = _tokenAuthService.CreateAccessToken(serviceStatus.Result!);
            var refreshToken = _tokenAuthService.CreateRefreshToken();

            return Ok(new JwtDto
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken,
                Expires = _config.GetValue<int>("Jwt:ExpiriationInDays") * 24 * 60
            });
        }
    }
}
