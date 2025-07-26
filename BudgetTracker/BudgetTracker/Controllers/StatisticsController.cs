using BudgetTracker.Configurations.RequestConfig;
using BudgetTracker.Infrastructure.Requests.Utils;
using BudgetTracker.Infrastructure.Status;
using BudgetTracker.Services.AppServices.Interfaces;
using Microsoft.AspNetCore.Mvc;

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

            return Ok(serviceStatus.Result);
        }
    }
}
