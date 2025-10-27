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
using System.ComponentModel.DataAnnotations;

namespace BudgetTracker.Controllers
{
    [Authorize(Policy = AuthorizationPolicies.EmailVerified)]
    [Route("api/[controller]")]
    [ApiController]
    public class PaginationController : ControllerBase
    {
        private readonly IConfiguration _config;
        private readonly IPaginationAppService _paginationAppService;
        private readonly string[]? _allowedPaymentCategoryTypesQuery;
        private readonly ErrorModelUtils _errorResponse;

        public PaginationController(
            IConfiguration config,
            IPaginationAppService paginationAppService)
        {
            _errorResponse = new ErrorModelUtils();
            _paginationAppService = paginationAppService;
            _config = config;

            _allowedPaymentCategoryTypesQuery = _config
            .GetSection("Application:Request:AllowedPaymentCategoryQuery:Types")
            .Get<string[]>();
        }

        /// <summary>
        /// Returns budget payments total pages
        /// </summary>
        /// <param name="guid">Budget guid.</param>
        /// <param name="pageSize">Page size (required).</param>
        /// <param name="fromDate">Date in format dd/MM/yyyy (optional)</param>
        /// <param name="toDate">Date in format dd/MM/yyyy (optional)</param>
        [SwaggerResponse(200, "Ok", typeof(ReturnPageDto))]
        [SwaggerResponse(400, "Bad Bequest", typeof(ResponseErrorModel))]
        [HttpGet(ApiRoutesConfig.Pagination.BudgetPayments)]
        public async Task<IActionResult> GetBudgetPaymentsPages(
            Guid guid,
            [Required] int pageSize,
            string? fromDate,
            string? toDate)
        {
            var serviceStatus = await _paginationAppService
                .GetBudgetPaymentsPagesAsync(
                    guid,
                    pageSize,
                    fromDate,
                    toDate);

            if (serviceStatus.Status != Status.SUCCESS)
            {
                return StatusCode(
                    512,
                    _errorResponse.Create512ErrorModel(HttpContext.Request.Path));
            }

            return Ok(serviceStatus.Result);
        }

        /// <summary>
        /// Returns budget incomes total pages
        /// </summary>
        /// <param name="guid">Budget guid.</param>
        /// <param name="pageSize">Page size (required).</param>
        /// <param name="fromDate">Date in format dd/MM/yyyy (optional)</param>
        /// <param name="toDate">Date in format dd/MM/yyyy (optional)</param>
        [SwaggerResponse(200, "Ok", typeof(ReturnPageDto))]
        [SwaggerResponse(400, "Bad Bequest", typeof(ResponseErrorModel))]
        [HttpGet(ApiRoutesConfig.Pagination.BudgetIncomes)]
        public async Task<IActionResult> GetBudgetIncomesPages(
            Guid guid,
            [Required] int pageSize,
            string? fromDate,
            string? toDate)
        {
            var serviceStatus = await _paginationAppService
                .GetBudgetIncomesPagesAsync(
                    guid,
                    pageSize,
                    fromDate,
                    toDate);

            if (serviceStatus.Status != Status.SUCCESS)
            {
                return StatusCode(
                    512,
                    _errorResponse.Create512ErrorModel(HttpContext.Request.Path));
            }

            return Ok(serviceStatus.Result);
        }

        /// <summary>
        /// Returns budget planned payments total pages
        /// </summary>
        /// <param name="guid">Budget guid.</param>
        /// <param name="pageSize">Page size (required).</param>
        /// <param name="fromDate">Date in format dd/MM/yyyy (optional)</param>
        /// <param name="toDate">Date in format dd/MM/yyyy (optional)</param>
        [SwaggerResponse(200, "Ok", typeof(ReturnPageDto))]
        [SwaggerResponse(400, "Bad Bequest", typeof(ResponseErrorModel))]
        [HttpGet(ApiRoutesConfig.Pagination.BudgetPlannedPayments)]
        public async Task<IActionResult> GetBudgetPlannedPaymentsPages(
            Guid guid,
            [Required] int pageSize,
            string? fromDate,
            string? toDate)
        {
            var serviceStatus = await _paginationAppService
                .GetBudgetPlannedPaymentsPagesAsync(
                    guid,
                    pageSize,
                    fromDate,
                    toDate);

            if (serviceStatus.Status != Status.SUCCESS)
            {
                return StatusCode(
                    512,
                    _errorResponse.Create512ErrorModel(HttpContext.Request.Path));
            }

            return Ok(serviceStatus.Result);
        }

        /// <summary>
        /// Returns payment categories pages by type
        /// </summary>
        /// <param name="type">Payment category type: needs, wants, savings (required).</param>
        /// <param name="pageSize">Page size (required).</param>
        [SwaggerResponse(200, "Ok", typeof(ReturnPageDto))]
        [SwaggerResponse(400, "Bad Bequest", typeof(ResponseErrorModel))]
        [HttpGet(ApiRoutesConfig.Pagination.CategoryPayment)]
        public async Task<IActionResult> GetCategoriesPages(
            [Required] string type,
            [Required] int pageSize)
        {
            if (!string.IsNullOrEmpty(type) &&
                !_allowedPaymentCategoryTypesQuery!.Contains(type, StringComparer.OrdinalIgnoreCase))
            {
                string message = $"{_config["Application:ErrorMessages:Query"]} " +
                    $"(type '{type}' is not allowed)";
                return BadRequest(_errorResponse
                    .Create400ErrorModel(HttpContext.Request.Path, message));
            }

            var serviceStatus = await _paginationAppService
                .GetCategoryPagesAsync(
                    type,
                    pageSize);

            if (serviceStatus.Status != Status.SUCCESS)
            {
                return StatusCode(
                    512,
                    _errorResponse.Create512ErrorModel(HttpContext.Request.Path));
            }

            return Ok(serviceStatus.Result);
        }

        /// <summary>
        /// Returns income categories pages
        /// </summary>
        /// <param name="pageSize">Page size (required).</param>
        [SwaggerResponse(200, "Ok", typeof(ReturnPageDto))]
        [SwaggerResponse(400, "Bad Bequest", typeof(ResponseErrorModel))]
        [HttpGet(ApiRoutesConfig.Pagination.CategoryIncome)]
        public async Task<IActionResult> GetIncomeCategoryPages(
            [Required] int pageSize)
        {
            var serviceStatus = await _paginationAppService
                .GetIncomeCategoryPagesAsync(
                    pageSize);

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
