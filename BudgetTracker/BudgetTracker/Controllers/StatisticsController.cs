using BudgetTracker.Configurations.RequestConfig;
using BudgetTracker.Infrastructure.Requests.Utils;
using BudgetTracker.Infrastructure.Status;
using BudgetTracker.Models.ErrorModels;
using BudgetTracker.Services.AppServices.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace BudgetTracker.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StatisticsController : ControllerBase
    {
        private readonly IStatisticsAppService _statisticsAppService;
        private readonly ErrorModelUtils _errorResponse;

        public StatisticsController(IStatisticsAppService statisticsAppService)
        {
            _statisticsAppService = statisticsAppService;
            _errorResponse = new ErrorModelUtils();
        }

        /// <summary>
        /// Returns a sum of income by custom category names.
        /// </summary>
        /// <param name="guid">Budget unique identifier.</param>
        [SwaggerResponse(200, "Ok", typeof(Dictionary<string, Dictionary<string, decimal>>))]
        [SwaggerResponse(400, "Bad Bequest", typeof(ResponseErrorModel))]
        [SwaggerResponse(404, "Not found", typeof(ResponseErrorModel))]
        [HttpGet(ApiRoutesConfig.BudgetGuidIncomes)]
        public async Task<IActionResult> GetBudgetIncomeStats(Guid guid)
        {
            var serviceStatus = await _statisticsAppService
                .GetBudgetIncomeStatisticsAsync(
                    guid);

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
        /// Returns a sum of regural payments by custom category names.
        /// </summary>
        /// <param name="guid">Budget unique identifier.</param>
        [SwaggerResponse(200, "Ok", typeof(Dictionary<string, Dictionary<string, decimal>>))]
        [SwaggerResponse(400, "Bad Bequest", typeof(ResponseErrorModel))]
        [SwaggerResponse(404, "Not found", typeof(ResponseErrorModel))]
        [HttpGet(ApiRoutesConfig.BudgetGuidReguralPayments)]
        public async Task<IActionResult> GetBudgetReguralPaymentStats(Guid guid)
        {
            var serviceStatus = await _statisticsAppService
                .GetBudgetReguralPaymentStatisticsAsync(
                    guid);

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

        [HttpGet(ApiRoutesConfig.BudgetGuidPlannedPayments)]
        public async Task<IActionResult> GetBudgetPlannedPaymentStats(Guid guid)
        {
            var serviceStatus = await _statisticsAppService
                .GetBudgetPlannedPaymentStatisticsAsync(
                    guid);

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
