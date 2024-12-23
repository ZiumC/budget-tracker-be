using AutoMapper;
using BudgetTracker.Infrastructure;
using BudgetTracker.Infrastructure.Requests.Routes;
using BudgetTracker.Infrastructure.Requests.Utils;
using BudgetTracker.Models.Dtos;
using BudgetTracker.Models.ErrorModels;
using BudgetTracker.Services.DatabaseServices.BudgetService;
using BudgetTracker.Services.DatabaseServices.IncomeService;
using BudgetTracker.Services.DatabaseServices.PaymentService;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace BudgetTracker.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BudgetsController : ControllerBase
    {
        private readonly IMapper _mapper;
        private readonly IPaymentDbService _paymentdbService;
        private readonly IIncomeDbService _incomeDbService;
        private readonly IBudgetDbService _budgetdbService;
        private readonly ErrorModelUtils _errorResponse;
        private readonly DateTime _test;

        public BudgetsController(
            IMapper mapper,
            IPaymentDbService paymentdbService,
            IIncomeDbService incomeDbService,
            IBudgetDbService budgetDbService)
        {
            _mapper = mapper;
            _paymentdbService = paymentdbService;
            _incomeDbService = incomeDbService;
            _budgetdbService = budgetDbService;
            _errorResponse = new ErrorModelUtils();
            _test = new DateTime(DateTime.Now.Year, 1, 1);
        }

        /// <summary>
        /// Returns budget payments by budget guid
        /// </summary>
        /// <param name="guid">Budget unique identifier.</param>
        /// <param name="fromDate">Date in format dd/MM/yyyy (optional).</param>
        /// <param name="toDate">Date in format dd/MM/yyyy (optional).</param>
        /// <param name="orderBy">Sorting data by ASC or DESC (optional).</param>
        /// <param name="page">Page number (optional).</param>
        /// <param name="pageSize">Page size (optional).</param>
        /// <returns>A budget payment object list.</returns>
        [SwaggerResponse(200, "Ok", typeof(PaymentDto[]))]
        [SwaggerResponse(400, "Bad Bequest", typeof(ResponseErrorModel))]
        [SwaggerResponse(404, "Not found", typeof(ResponseErrorModel))]
        [HttpGet(ApiRoutes.BudgetPaymentsPath)]
        public async Task<IActionResult> GetBudgetPayments(
            Guid guid,
            string? fromDate,
            string? toDate,
            string? orderBy,
            int page = 1,
            int pageSize = 15)
        {
            DateTime? from = ParameterUtils.ParseDate(fromDate);
            DateTime? to = ParameterUtils.ParseDate(toDate);
            var paymentsEntities = await _paymentdbService
                .GetBudgetPaymentsAsync(guid, page, pageSize, from, to, orderBy);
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
        /// <param name="fromDate">Date in format dd/MM/yyyy (optional).</param>
        /// <param name="toDate">Date in format dd/MM/yyyy (optional).</param>
        /// <param name="orderBy">Sorting data by ASC or DESC (optional).</param>
        /// <param name="page">Page number (optional).</param>
        /// <param name="pageSize">PageSize number (optional).</param>
        /// <returns>A budget incomes object list.</returns>
        [SwaggerResponse(200, "Ok", typeof(IncomeDto[]))]
        [SwaggerResponse(400, "Bad Bequest", typeof(ResponseErrorModel))]
        [SwaggerResponse(404, "Not found", typeof(ResponseErrorModel))]
        [HttpGet(ApiRoutes.BudgetIncomesPath)]
        public async Task<IActionResult> GetBudgetIncomes(
            Guid guid,
            string? fromDate,
            string? toDate,
            string? orderBy,
            int page = 1,
            int pageSize = 10)
        {
            DateTime? from = ParameterUtils.ParseDate(fromDate);
            DateTime? to = ParameterUtils.ParseDate(toDate);
            var paymentsEntities = await _incomeDbService
                .GetBudgetIncomesAsync(guid, page, pageSize, from, to, orderBy);
            if (paymentsEntities == null || paymentsEntities.Count() == 0)
            {
                return NotFound(_errorResponse.Create404ErrorModel(HttpContext.Request.Path));
            }

            return Ok(_mapper.Map<IncomeDto[]>(paymentsEntities));
        }

        /// <summary>
        /// Returns budget by guid
        /// </summary>
        /// <param name="guid">Budget unique identifier.</param>
        /// <returns>A budget incomes object.</returns>
        [SwaggerResponse(200, "Ok", typeof(GetBudgetDto))]
        [SwaggerResponse(400, "Bad Bequest", typeof(ResponseErrorModel))]
        [SwaggerResponse(404, "Not found", typeof(ResponseErrorModel))]
        [HttpGet(ApiRoutes.GuidPath)]
        public async Task<IActionResult> GetBudget(Guid guid)
        {
            var budgetEntity = await _budgetdbService.GetBudgetAsync(guid);
            if (budgetEntity == null)
            {
                return NotFound(_errorResponse.Create404ErrorModel(HttpContext.Request.Path));
            }

            return Ok(_mapper.Map<GetBudgetDto>(budgetEntity));
        }

        /// <summary>
        /// Returns budgets
        /// </summary>
        /// <param name="fromDate">Date in format dd/MM/yyyy (optional).</param>
        /// <param name="toDate">Date in format dd/MM/yyyy (optional).</param>
        /// <param name="orderBy">Sorting data by ASC or DESC (optional).</param>
        /// <param name="page">Page number (optional).</param>
        /// <param name="pageSize">Page size number (optional).</param>
        /// <returns>A list of budget objects.</returns>
        [SwaggerResponse(200, "Ok", typeof(GetBudgetDto[]))]
        [SwaggerResponse(400, "Bad Bequest", typeof(ResponseErrorModel))]
        [SwaggerResponse(404, "Not found", typeof(ResponseErrorModel))]
        [HttpGet]
        public async Task<IActionResult> GetBudgets(
            string? fromDate,
            string? toDate,
            string? orderBy,
            int page = 1,
            int pageSize = 12)
        {
            DateTime? from = ParameterUtils.ParseDate(fromDate);
            DateTime? to = ParameterUtils.ParseDate(toDate);
            var budgetEntities = await _budgetdbService
                .GetBudgetsAsync(page, pageSize, from, to, orderBy);
            if (budgetEntities == null || budgetEntities.Count() == 0)
            {
                return NotFound(_errorResponse.Create404ErrorModel(HttpContext.Request.Path));
            }

            return Ok(_mapper.Map<GetBudgetDto[]>(budgetEntities));
        }

        [HttpPost(ApiRoutes.BudgetIncomesPath)]
        public async Task<IActionResult> CreateBudgetIncome(
            Guid guid, 
            [FromBody] PostBudgetDto budgetDto) 
        {
            return Ok();
        }
    }
}
