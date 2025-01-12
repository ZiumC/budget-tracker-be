using BudgetTracker.Configurations.RequestConfig;
using BudgetTracker.Services.BusinessServices;
using Microsoft.AspNetCore.Mvc;

namespace BudgetTracker.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PagingController : ControllerBase
    {
        private readonly IBudgetBusinessService _budgetBusinessService;

        public PagingController(IBudgetBusinessService budgetBusinessService)
        {
            _budgetBusinessService = budgetBusinessService;
        }

        [HttpGet(ApiRoutesConfig.BudgetPath)]
        public async Task<IActionResult> GetBudgetPages(int pageSize)
        {
            var pageDto = await _budgetBusinessService.GetBudgetPages(pageSize);
            return Ok(pageDto);
        }
    }
}
