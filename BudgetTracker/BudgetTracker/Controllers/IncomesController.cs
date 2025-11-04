using BudgetTracker.Configurations.RequestConfig;
using BudgetTracker.Infrastructure.Authorization.Policies;
using BudgetTracker.Infrastructure.Requests.Utils;
using BudgetTracker.Infrastructure.Status;
using BudgetTracker.Models.Dtos;
using BudgetTracker.Models.ErrorModels;
using BudgetTracker.Services.AppServices.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace BudgetTracker.Controllers
{
    [Authorize(Policy = AuthorizationPolicies.EmailVerified)]
    [Route("api/[controller]")]
    [ApiController]
    public class IncomesController : ControllerBase
    {
        private readonly IIncomeAppService _incomeAppService;
        private readonly IConfiguration _config;
        private readonly ErrorModelUtils _errorResponse;

        public IncomesController(
            IIncomeAppService incomeAppService,
            IConfiguration config)
        {
            _incomeAppService = incomeAppService;
            _config = config;
            _errorResponse = new ErrorModelUtils();
        }

        /// <summary>
        /// Returns income by guid
        /// </summary>
        /// <param name="guid">Budget unique identifier.</param>
        /// <returns>A income object.</returns>
        [SwaggerResponse(200, "Ok", typeof(GetIncomeDto))]
        [SwaggerResponse(400, "Bad Bequest", typeof(ResponseErrorModel))]
        [SwaggerResponse(404, "Not found", typeof(ResponseErrorModel))]
        [HttpGet(ApiRoutesConfig.GuidPath)]
        public async Task<IActionResult> GetIncome(Guid guid)
        {
            var serviceStatus = await _incomeAppService
                .GetIncomeAsync(guid);

            if (serviceStatus.Status == Status.NOT_FOUND)
            {
                return NotFound(_errorResponse
                    .Create404ErrorModel(HttpContext.Request.Path));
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
        /// Updates income by guid
        /// </summary>
        /// <param name="guid">Income unique identifier.</param>
        /// <param name="incomeDto">Income data.</param>
        [SwaggerResponse(204, "No Content")]
        [SwaggerResponse(400, "Bad Bequest", typeof(ResponseErrorModel))]
        [SwaggerResponse(404, "Not found", typeof(ResponseErrorModel))]
        [SwaggerResponse(422, "Unprocessable Entity", typeof(ResponseErrorModel))]
        [HttpPut(ApiRoutesConfig.GuidPath)]
        public async Task<IActionResult> UpdateIncome(Guid guid, PutIncomeDto incomeDto)
        {
            var serviceStatus = await _incomeAppService
                .UpdateIncomeAsync(
                    guid,
                    incomeDto);

            if (serviceStatus.Status == Status.NOT_FOUND)
            {
                return NotFound(_errorResponse
                    .Create404ErrorModel(HttpContext.Request.Path));
            }

            if (serviceStatus.Status == Status.VALIDATION_FAILURE)
            {
                return UnprocessableEntity(_errorResponse
                    .Create422ErrorModel(
                        HttpContext.Request.Path,
                        _config["Application:ErrorMessages:Model"]));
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
        /// Deletes income by guid
        /// </summary>
        /// <param name="guid">Income guid.</param>
        [SwaggerResponse(204, "No Content")]
        [SwaggerResponse(400, "Bad Bequest", typeof(ResponseErrorModel))]
        [SwaggerResponse(404, "Not found", typeof(ResponseErrorModel))]
        [HttpDelete(ApiRoutesConfig.GuidPath)]
        public async Task<IActionResult> DeleteIncome(Guid guid)
        {
            var serviceStatus = await _incomeAppService
                .DeleteIncomeWithAssignmentAsync(guid);

            if (serviceStatus.Status == Status.NOT_FOUND)
            {
                return NotFound(_errorResponse
                    .Create404ErrorModel(HttpContext.Request.Path));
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
        /// Returns income assignment by guid
        /// </summary>
        /// <param name="guid">Income unique identifier.</param>
        [SwaggerResponse(200, "Ok", typeof(GetIncomeAssignmentDto))]
        [SwaggerResponse(400, "Bad Bequest", typeof(ResponseErrorModel))]
        [SwaggerResponse(404, "Not found", typeof(ResponseErrorModel))]
        [HttpGet(ApiRoutesConfig.Income.Assignment)]
        public async Task<IActionResult> GetIncomeAssignment(Guid guid)
        {
            var serviceStatus = await _incomeAppService
                .GetIncomeCategoryAssignmentAsync(guid);

            if (serviceStatus.Status == Status.NOT_FOUND)
            {
                return NotFound(_errorResponse
                    .Create404ErrorModel(HttpContext.Request.Path));
            }

            if (serviceStatus.Status != Status.SUCCESS)
            {
                return StatusCode(
                    512,
                    _errorResponse.Create512ErrorModel(HttpContext.Request.Path));
            }

            return Ok(serviceStatus.Result);
        }
    }
}
