using AutoMapper;
using BudgetTracker.Infrastructure.Requests.Routes;
using BudgetTracker.Infrastructure.Requests.Utils;
using BudgetTracker.Models.Dtos;
using BudgetTracker.Models.ErrorModels;
using BudgetTracker.Services.DatabaseServices.BudgetService;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace BudgetTracker.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BudgetsController : ControllerBase
    {
        private readonly IMapper _mapper;
        private readonly IConfiguration _config;
        private readonly IBudgetDbService _budgetDbService;
        private readonly ErrorModelCreator _errorResponse;

        public BudgetsController(
            IMapper mapper,
            IConfiguration config,
            IBudgetDbService budgetDbService)
        {
            _mapper = mapper;
            _config = config;
            _budgetDbService = budgetDbService;
            _errorResponse = new ErrorModelCreator();
        }

        /// <summary>
        /// Returns budget payments by budget guid
        /// </summary>
        /// <param name="guid">Budget unique identifier.</param>
        /// <param name="page">Page number (optional).</param>
        /// <param name="pageSize">Page size (optional).</param>
        /// <returns>A budget payment object list.</returns>
        [SwaggerResponse(200, "Ok", typeof(PaymentDto[]))]
        [SwaggerResponse(400, "Bad Bequest", typeof(ResponseErrorModel))]
        [SwaggerResponse(404, "Not found", typeof(ResponseErrorModel))]
        [SwaggerResponse(422, "Unprocessable Entity", typeof(ResponseErrorModel))]
        [HttpGet(ApiRoutes.BudgetPaymentsPath)]
        public async Task<IActionResult> GetBudgetPayments(Guid guid, int page = 1, int pageSize = 15)
        {
            var paymentsEntities = await _budgetDbService.GetBudgetPaymentsAsync(guid, page, pageSize);
            if (paymentsEntities == null || paymentsEntities.Count() == 0)
            {
                return NotFound(_errorResponse.Create404ErrorModel(HttpContext.Request.Path));
            }

            return Ok(_mapper.Map<PaymentDto[]>(paymentsEntities));
        }

        /// <summary>
        /// Returns budget incomes by budget guid
        /// </summary>
        /// <param name="guid">Budget unique identifier.</param>
        /// <param name="page">Page number (optional).</param>
        /// <param name="pageSize">PageSize number (optional).</param>
        /// <returns>A budget incomes object list.</returns>
        [SwaggerResponse(200, "Ok", typeof(IncomeDto[]))]
        [SwaggerResponse(400, "Bad Bequest", typeof(ResponseErrorModel))]
        [SwaggerResponse(404, "Not found", typeof(ResponseErrorModel))]
        [SwaggerResponse(422, "Unprocessable Entity", typeof(ResponseErrorModel))]
        [HttpGet(ApiRoutes.BudgetIncomesPath)]
        public async Task<IActionResult> GetBudgetIncomes(Guid guid, int page = 1, int pageSize = 10)
        {
            var paymentsEntities = await _budgetDbService.GetBudgetIncomesAsync(guid, page, pageSize);
            if (paymentsEntities == null || paymentsEntities.Count() == 0)
            {
                return NotFound(_errorResponse.Create404ErrorModel(HttpContext.Request.Path));
            }

            return Ok(_mapper.Map<IncomeDto[]>(paymentsEntities));
        }
    }
}
