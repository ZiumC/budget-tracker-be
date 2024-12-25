using AutoMapper;
using BudgetTracker.Infrastructure.Requests.Routes;
using BudgetTracker.Infrastructure.Requests.Utils;
using BudgetTracker.Models.DatabaseModel;
using BudgetTracker.Models.Dtos;
using BudgetTracker.Models.ErrorModels;
using BudgetTracker.Services.BusinessServices;
using BudgetTracker.Services.DatabaseServices.BudgetService;
using BudgetTracker.Services.DatabaseServices.IncomeService;
using BudgetTracker.Services.DatabaseServices.PaymentService;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using System.ComponentModel.DataAnnotations;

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
        private readonly IConfiguration _config;
        private readonly IBudgetBusinessService _budgetBusinessService;
        private readonly ErrorModelUtils _errorResponse;

        public BudgetsController(
            IMapper mapper,
            IPaymentDbService paymentdbService,
            IIncomeDbService incomeDbService,
            IBudgetDbService budgetDbService,
            IConfiguration config,
            IBudgetBusinessService budgetBusinessService)
        {
            _mapper = mapper;
            _paymentdbService = paymentdbService;
            _incomeDbService = incomeDbService;
            _budgetdbService = budgetDbService;
            _config = config;
            _budgetBusinessService = budgetBusinessService;
            _errorResponse = new ErrorModelUtils();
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
        [SwaggerResponse(200, "Ok", typeof(GetPaymentDto[]))]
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

            return Ok(_mapper.Map<GetPaymentDto[]>(paymentsEntities));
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
        [SwaggerResponse(200, "Ok", typeof(GetIncomeDto[]))]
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

            return Ok(_mapper.Map<GetIncomeDto[]>(paymentsEntities));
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
            var budgetEntity = await _budgetdbService.GetBudgetEntityAsync(guid);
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

            var budgets = await  _budgetBusinessService
                .GetBudgetsAsync(page, pageSize, from, to, orderBy);

            if (budgets == null || budgets.Count() == 0)
            {
                return NotFound(_errorResponse.Create404ErrorModel(HttpContext.Request.Path));
            }

            return Ok(_mapper.Map<GetBudgetDto[]>(budgets));
        }

        /// <summary>
        /// Creates income in budget
        /// </summary>
        /// <param name="guid">Budget id.</param>
        /// <param name="incomeDto">Income data.</param>
        /// <returns>An id of inserted entity.</returns>
        [SwaggerResponse(200, "Ok", typeof(ReturnGuidDto))]
        [SwaggerResponse(400, "Bad Bequest", typeof(ResponseErrorModel))]
        [SwaggerResponse(404, "Not found", typeof(ResponseErrorModel))]
        [SwaggerResponse(422, "Unprocessable Entity", typeof(ResponseErrorModel))]
        [HttpPost(ApiRoutes.BudgetIncomePath)]
        public async Task<IActionResult> CreateBudgetIncome(
            Guid guid,
            PostIncomeDto incomeDto)
        {
            var budgetEntity = await _budgetdbService.GetBudgetEntityAsync(guid);
            if (budgetEntity == null)
            {
                return NotFound(_errorResponse.Create404ErrorModel(HttpContext.Request.Path));
            }

            Income mappedIncome = _mapper.Map<Income>(incomeDto);
            mappedIncome.Budget = budgetEntity;
            mappedIncome.DateUpdated = DateTime.Now;
            var insertedIncomeId = await _incomeDbService
                .CreateBudgetIncomeAsync(mappedIncome);

            if (insertedIncomeId == null)
            {
                string? message = _config["Application:ErrorMessages:Model"];
                return UnprocessableEntity(_errorResponse.Create422ErrorModel(
                    HttpContext.Request.Path,
                    message));
            }

            return Ok(new ReturnGuidDto
            {
                Id = insertedIncomeId
            });
        }

        /// <summary>
        /// Creates payment in budget
        /// </summary>
        /// <param name="guid">Budget id.</param>
        /// <param name="paymentDto">Payment data.</param>
        /// <returns>An id of inserted entity.</returns>
        [SwaggerResponse(200, "Ok", typeof(ReturnGuidDto))]
        [SwaggerResponse(400, "Bad Bequest", typeof(ResponseErrorModel))]
        [SwaggerResponse(404, "Not found", typeof(ResponseErrorModel))]
        [SwaggerResponse(422, "Unprocessable Entity", typeof(ResponseErrorModel))]
        [HttpPost(ApiRoutes.BudgetPaymentPath)]
        public async Task<IActionResult> CreateBudgetPayment(
            Guid guid,
            PostPaymentDto paymentDto)
        {
            var budgetEntity = await _budgetdbService.GetBudgetEntityAsync(guid);
            if (budgetEntity == null)
            {
                return NotFound(_errorResponse.Create404ErrorModel(HttpContext.Request.Path));
            }

            Payment mappedPayment = _mapper.Map<Payment>(paymentDto);
            mappedPayment.Budget = budgetEntity;
            mappedPayment.DateUpdated = DateTime.Now;
            var insertedPaymentId = await _paymentdbService
                .CreateBudgetPaymentAsync(mappedPayment);

            if (insertedPaymentId == null)
            {
                string? message = _config["Application:ErrorMessages:Model"];
                return UnprocessableEntity(_errorResponse.Create422ErrorModel(
                    HttpContext.Request.Path,
                    message));
            }

            return Ok(new ReturnGuidDto
            {
                Id = insertedPaymentId
            });
        }

        /// <summary>
        /// Creates budget
        /// </summary>
        /// <param name="budgetDate">Budget date (dd/MMM/yyyy).</param>
        /// <returns></returns>
        [SwaggerResponse(200, "Ok", typeof(ReturnGuidDto))]
        [SwaggerResponse(400, "Bad Bequest", typeof(ResponseErrorModel))]
        [SwaggerResponse(409, "Conflict", typeof(ResponseErrorModel))]
        [SwaggerResponse(422, "Unprocessable Entity", typeof(ResponseErrorModel))]
        [HttpPost]
        public async Task<IActionResult> CreateBudget([Required] string budgetDate)
        {
            var parsedBudgetDate = ParameterUtils.ParseDate(budgetDate);
            if (!parsedBudgetDate.HasValue)
            {
                return UnprocessableEntity(_errorResponse.Create422ErrorModel(
                    HttpContext.Request.Path,
                    _config["Application:ErrorMessages:Model"]));
            }

            Guid? createdBudgetId = await _budgetBusinessService
                .CreateBudgetAsync(parsedBudgetDate.Value);

            if (createdBudgetId == null)
            {
                return Conflict(_errorResponse.Create409ErrorModel(
                    HttpContext.Request.Path,
                    _config["Application:ErrorMessages:Conflict"]));
            }

            return Ok(new ReturnGuidDto
            {
                Id = createdBudgetId
            });
        }
    }
}
