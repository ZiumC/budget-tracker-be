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
        private readonly ErrorModelUtils _errorResponse;
        private readonly IUserAppService _userAppService;
        private readonly IConfiguration _config;

        public UsersController(
            IConfiguration config,
            IUserAppService userAppService)
        {
            _userAppService = userAppService;
            _config = config;
            _errorResponse = new ErrorModelUtils();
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

        [HttpPost(ApiRoutesConfig.User.Confirm)]
        public async Task<IActionResult> ConfirmUserEmail()
        {

            return NoContent();
        }
    }
}
