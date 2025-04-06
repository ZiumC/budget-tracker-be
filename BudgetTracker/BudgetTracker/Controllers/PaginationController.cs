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
        private readonly IPaginationBusinessService _paginationBusinessService;

        public PaginationController(IPaginationBusinessService paginationBusinessService)
        {
            _paginationBusinessService = paginationBusinessService;
        }

        /* TO DO later
        /// <summary>
        /// Returns budget total pages.
        /// </summary>
        /// <param name="pageSize">Page size.</param>
        /// <returns>Total pages</returns>
        [SwaggerResponse(200, "Ok", typeof(ReturnPageDto))]
        [SwaggerResponse(400, "Bad Bequest", typeof(ResponseErrorModel))]
        [HttpGet(ApiRoutesConfig.BudgetsPath)]
        public async Task<IActionResult> GetBudgetPages([Required] int pageSize)
        {
            var pageDto = await _budgetBusinessService.GetBudgetPages(pageSize);
            return Ok(pageDto);
        }
        */

        /// <summary>
        /// Returns budget payments total pages
        /// </summary>
        /// <param name="guid">Budget guid.</param>
        /// <param name="pageSize">Page size.</param>
        /// <param name="fromDate">Date in format dd/MM/yyyy (optional)</param>
        /// <param name="toDate">Date in format dd/MM/yyyy (optional)</param>
        [SwaggerResponse(200, "Ok", typeof(ReturnPageDto))]
        [SwaggerResponse(400, "Bad Bequest", typeof(ResponseErrorModel))]
        [HttpGet(ApiRoutesConfig.PaginateBudgetPaymentsPath)]
        public async Task<IActionResult> GetBudgetPaymentsPages(
            Guid guid,
            [Required] int pageSize,
            string? fromDate,
            string? toDate)
        {
            var pageDto = await _paginationBusinessService
                .GetBudgetPaymentsPagesAsync(
                    guid,
                    pageSize,
                    fromDate,
                    toDate);

            return Ok(pageDto);
        }

        /// <summary>
        /// Returns budget incomes total pages
        /// </summary>
        /// <param name="guid">Budget guid.</param>
        /// <param name="pageSize">Page size.</param>
        /// <param name="fromDate">Date in format dd/MM/yyyy (optional)</param>
        /// <param name="toDate">Date in format dd/MM/yyyy (optional)</param>
        [SwaggerResponse(200, "Ok", typeof(ReturnPageDto))]
        [SwaggerResponse(400, "Bad Bequest", typeof(ResponseErrorModel))]
        [HttpGet(ApiRoutesConfig.PaginateBudgetIncomesPath)]
        public async Task<IActionResult> GetBudgetIncomesPages(
            Guid guid,
            [Required] int pageSize,
            string? fromDate,
            string? toDate)
        {
            var pageDto = await _paginationBusinessService
                .GetBudgetIncomesPagesAsync(
                    guid,
                    pageSize,
                    fromDate,
                    toDate);

            return Ok(pageDto);
        }

        /// <summary>
        /// Returns budget planned payments total pages
        /// </summary>
        /// <param name="guid">Budget guid.</param>
        /// <param name="pageSize">Page size.</param>
        /// <param name="fromDate">Date in format dd/MM/yyyy (optional)</param>
        /// <param name="toDate">Date in format dd/MM/yyyy (optional)</param>
        [SwaggerResponse(200, "Ok", typeof(ReturnPageDto))]
        [SwaggerResponse(400, "Bad Bequest", typeof(ResponseErrorModel))]
        [HttpGet(ApiRoutesConfig.PaginateBudgetPlannedPaymentsPath)]
        public async Task<IActionResult> GetBudgetPlannedPaymentsPages(
            Guid guid,
            [Required] int pageSize,
            string? fromDate,
            string? toDate)
        {
            var pageDto = await _paginationBusinessService
                .GetBudgetPlannedPaymentsPagesAsync(
                    guid,
                    pageSize,
                    fromDate,
                    toDate);

            return Ok(pageDto);
        }
    }
}
