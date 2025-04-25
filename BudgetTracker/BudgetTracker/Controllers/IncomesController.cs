using BudgetTracker.Configurations.RequestConfig;
using BudgetTracker.Infrastructure.Requests.Utils;
using BudgetTracker.Infrastructure.Status;
using BudgetTracker.Models.Dtos;
using BudgetTracker.Models.ErrorModels;
using BudgetTracker.Services.AppServices.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace BudgetTracker.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class IncomesController : ControllerBase
    {
        private readonly IConfiguration _config;
        private readonly IIncomeAppService _incomeAppService;
        private readonly ErrorModelUtils _errorResponse;

        public IncomesController(
            IConfiguration config,
            IIncomeAppService incomeAppService)
        {
            _config = config;
            _incomeAppService = incomeAppService;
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

            if (serviceStatus.Status == Status.SUCCESS)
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
            bool? isUpdated = await _incomeAppService
                .UpdateIncomeAsync(guid, incomeDto);

            if (!isUpdated.HasValue)
            {
                return NotFound(_errorResponse
                    .Create404ErrorModel(HttpContext.Request.Path));
            }

            if (isUpdated.HasValue && !isUpdated.Value)
            {
                return UnprocessableEntity(
                    _errorResponse.Create422ErrorModel(
                        HttpContext.Request.Path,
                        _config["Application:ErrorMessages:Model"])
                    );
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
            bool? isDeleted = await _incomeAppService
                .DeleteIncomeAsync(guid);

            if (isDeleted == null)
            {

                return NotFound(_errorResponse
                    .Create404ErrorModel(HttpContext.Request.Path));
            }

            if (isDeleted.HasValue && !isDeleted.Value)
            {
                return BadRequest(_errorResponse
                    .Create400ErrorModel(HttpContext.Request.Path));
            }

            return NoContent();
        }
    }
}
