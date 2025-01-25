using BudgetTracker.Configurations.RequestConfig;
using BudgetTracker.Models.Dtos;
using BudgetTracker.Models.ErrorModels;
using BudgetTracker.Services.BusinessServices;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using System.ComponentModel.DataAnnotations;

namespace BudgetTracker.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaginationController : ControllerBase
    {
        private readonly IBudgetBusinessService _budgetBusinessService;

        public PaginationController(IBudgetBusinessService budgetBusinessService)
        {
            _budgetBusinessService = budgetBusinessService;
        }

        /// <summary>
        /// Returns budget total pages.
        /// </summary>
        /// <param name="pageSize">Page size number.</param>
        /// <returns>Total pages</returns>
        [SwaggerResponse(200, "Ok", typeof(ReturnPageDto))]
        [SwaggerResponse(400, "Bad Bequest", typeof(ResponseErrorModel))]
        [HttpGet(ApiRoutesConfig.BudgetsPath)]
        public async Task<IActionResult> GetBudgetPages([Required] int pageSize)
        {
            var pageDto = await _budgetBusinessService.GetBudgetPages(pageSize);
            return Ok(pageDto);
        }

        [HttpGet(ApiRoutesConfig.PaginateBudgetPaymentsPath)]
        public async Task<IActionResult> GetBudgetPaymentsPages(
            Guid guid,
            [Required] int pageSize,
            string? fromDate,
            string? toDate)
        {
            var pageDto = await _budgetBusinessService
                .GetBudgetPaymentPages(
                    guid,
                    pageSize,
                    fromDate,
                    toDate);

            return Ok(pageDto);
        }
    }
}
