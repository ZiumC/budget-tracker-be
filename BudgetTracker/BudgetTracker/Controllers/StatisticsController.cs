using BudgetTracker.Configurations.RequestConfig;
using BudgetTracker.Infrastructure.Requests.Utils;
using BudgetTracker.Infrastructure.Status;
using BudgetTracker.Models.Dtos.Statistics;
using BudgetTracker.Models.ErrorModels;
using BudgetTracker.Services.AppServices.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using System.ComponentModel.DataAnnotations;

namespace BudgetTracker.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StatisticsController : ControllerBase
    {
        private readonly IStatisticsAppService _statisticsAppService;
        private readonly string[]? _allowedStatisticsTypes;
        private readonly ErrorModelUtils _errorResponse;
        private readonly IConfiguration _config;

        public StatisticsController(
            IConfiguration config,
            IStatisticsAppService statisticsAppService)
        {
            _statisticsAppService = statisticsAppService;
            _errorResponse = new ErrorModelUtils();

            _config = config;
            _allowedStatisticsTypes = config
                .GetSection("Application:Request:AllowedStatisticTypes:Types")
                .Get<string[]>();
        }

        /// <summary>
        /// Return total sum of planned payments, regurar payments and incomes
        /// </summary>
        /// <param name="guid">Budget unique identifier.</param>
        [SwaggerResponse(200, "Ok", typeof(GetStatsBaseSumDto))]
        [SwaggerResponse(400, "Bad Bequest", typeof(ResponseErrorModel))]
        [SwaggerResponse(404, "Not Found", typeof(ResponseErrorModel))]
        [HttpGet(ApiRoutesConfig.Statistics.Budget)]
        public async Task<IActionResult> GetBudgetSum(Guid guid)
        {
            var serviceStatus = await _statisticsAppService
                .GetBudgetSumAsync(guid);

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
        /// Returns a sum of income by custom category names.
        /// </summary>
        /// <param name="guid">Budget unique identifier.</param>
        [SwaggerResponse(200, "Ok", typeof(Dictionary<string, Dictionary<string, decimal>>))]
        [SwaggerResponse(400, "Bad Bequest", typeof(ResponseErrorModel))]
        [SwaggerResponse(404, "Not found", typeof(ResponseErrorModel))]
        [HttpGet(ApiRoutesConfig.Statistics.BudgetIncomes)]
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
        [HttpGet(ApiRoutesConfig.Statistics.BudgetPayments)]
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

        /// <summary>
        /// Returns a sum of planned payments by custom category names.
        /// </summary>
        /// <param name="guid">Budget unique identifier.</param>
        [SwaggerResponse(200, "Ok", typeof(Dictionary<string, Dictionary<string, decimal>>))]
        [SwaggerResponse(400, "Bad Bequest", typeof(ResponseErrorModel))]
        [SwaggerResponse(404, "Not found", typeof(ResponseErrorModel))]
        [HttpGet(ApiRoutesConfig.Statistics.BudgetPlannedPayments)]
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


        /// <summary>
        /// Returns a sum of general categories in budget (needs, wants, savings).
        /// </summary>
        /// <param name="guid">Budget unique identifier.</param>
        [SwaggerResponse(200, "Ok", typeof(GetCategoryStatsSumDto))]
        [SwaggerResponse(400, "Bad Bequest", typeof(ResponseErrorModel))]
        [SwaggerResponse(404, "Not Found", typeof(ResponseErrorModel))]
        [HttpGet(ApiRoutesConfig.Statistics.BudgetCategories)]
        public async Task<IActionResult> GetBudgetCategoriesStats(Guid guid)
        {
            var serviceStatus = await _statisticsAppService
                .GetBudgetCategoryStatisticsAsync(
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
        /// Returns a sum of incomes by categories in budget range. 
        /// </summary>
        /// <param name="fromDate">Budget date in format dd/MM/yyyy</param>
        /// <param name="toDate">Budget date in format dd/MM/yyyy</param>
        [SwaggerResponse(200, "Ok", typeof(Dictionary<string, Dictionary<string, decimal>>))]
        [SwaggerResponse(400, "Bad Bequest", typeof(ResponseErrorModel))]
        [SwaggerResponse(404, "Not found", typeof(ResponseErrorModel))]
        [HttpGet(ApiRoutesConfig.Statistics.Incomes)]
        public async Task<IActionResult> GetIncomeStatisticsInRange(
            [Required] string fromDate,
            [Required] string toDate)
        {
            var serviceStatus = await _statisticsAppService
                .GetIncomeStatsInRangeAsync(
                    fromDate,
                    toDate);

            if (serviceStatus.Status == Status.VALIDATION_FAILURE)
            {
                return BadRequest(_errorResponse
                  .Create400ErrorModel(
                    HttpContext.Request.Path,
                    serviceStatus.Message));
            }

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
        /// Returns a sum of regural payment by categories in budget range. 
        /// </summary>
        /// <param name="fromDate">Budget date in format dd/MM/yyyy</param>
        /// <param name="toDate">Budget date in format dd/MM/yyyy</param>
        [SwaggerResponse(200, "Ok", typeof(Dictionary<string, Dictionary<string, decimal>>))]
        [SwaggerResponse(400, "Bad Bequest", typeof(ResponseErrorModel))]
        [SwaggerResponse(404, "Not found", typeof(ResponseErrorModel))]
        [HttpGet(ApiRoutesConfig.Statistics.Payments)]
        public async Task<IActionResult> GetReguralPaymentStatisticsInRange(
            [Required] string fromDate,
            [Required] string toDate)
        {
            var serviceStatus = await _statisticsAppService
                .GetReguralPaymentStatsInRangeAsync(
                    fromDate,
                    toDate);

            if (serviceStatus.Status == Status.VALIDATION_FAILURE)
            {
                return BadRequest(_errorResponse
                  .Create400ErrorModel(
                    HttpContext.Request.Path,
                    serviceStatus.Message));
            }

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
        /// Returns a sum of planned payment by categories in budget range. 
        /// </summary>
        /// <param name="fromDate">Budget date in format dd/MM/yyyy</param>
        /// <param name="toDate">Budget date in format dd/MM/yyyy</param>
        [SwaggerResponse(200, "Ok", typeof(Dictionary<string, Dictionary<string, decimal>>))]
        [SwaggerResponse(400, "Bad Bequest", typeof(ResponseErrorModel))]
        [SwaggerResponse(404, "Not found", typeof(ResponseErrorModel))]
        [HttpGet(ApiRoutesConfig.Statistics.PlannedPayments)]
        public async Task<IActionResult> GetPlannedPaymentStatisticsInRange(
            [Required] string fromDate,
            [Required] string toDate)
        {
            var serviceStatus = await _statisticsAppService
                .GetPlannedPaymentStatsInRangeAsync(
                    fromDate,
                    toDate);

            if (serviceStatus.Status == Status.VALIDATION_FAILURE)
            {
                return BadRequest(_errorResponse
                  .Create400ErrorModel(
                    HttpContext.Request.Path,
                    serviceStatus.Message));
            }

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
        /// Returns a sum of general categories in budget range (needs, wants, savings).
        /// </summary>
        /// <param name="fromDate">Budget date in format dd/MM/yyyy</param>
        /// <param name="toDate">Budget date in format dd/MM/yyyy</param>
        [SwaggerResponse(200, "Ok", typeof(GetCategoryStatsSumDto))]
        [SwaggerResponse(400, "Bad Bequest", typeof(ResponseErrorModel))]
        [HttpGet(ApiRoutesConfig.Statistics.Categories)]
        public async Task<IActionResult> GetCategoriesStatsInRange(
            [Required] string fromDate,
            [Required] string toDate)
        {
            var serviceStatus = await _statisticsAppService
                .GetBudgetCategoryStatisticsAsync(
                    fromDate,
                    toDate);

            if (serviceStatus.Status == Status.VALIDATION_FAILURE)
            {
                return BadRequest(_errorResponse
                  .Create400ErrorModel(
                        HttpContext.Request.Path,
                        serviceStatus.Message));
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