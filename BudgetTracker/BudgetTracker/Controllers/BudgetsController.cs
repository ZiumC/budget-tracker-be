using BudgetTracker.Configurations.RequestConfig;
using BudgetTracker.Infrastructure.Authorization.Policies;
using BudgetTracker.Infrastructure.Requests.Utils;
using BudgetTracker.Infrastructure.Status;
using BudgetTracker.Models.Dtos;
using BudgetTracker.Models.ErrorModels;
using BudgetTracker.Services.AppServices.Interfaces;
using BudgetTracker.Services.AuthServices.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using System.ComponentModel.DataAnnotations;

namespace BudgetTracker.Controllers
{
    [Authorize(Policy = AuthorizationPolicies.EmailVerified)]
    [Route("api/[controller]")]
    [ApiController]
    public class BudgetsController : ControllerBase
    {
        private readonly IConfiguration _config;
        private readonly IBudgetAppService _budgetAppService;
        private readonly ICurrentUserService _currentUser;

        private readonly ErrorModelUtils _errorResponse;
        private readonly string[]? _allowedIncomeQuery;
        private readonly string[]? _allowedPaymentQuery;
        private readonly string[]? _allowedPlannedPaymentQuery;
        private readonly string[]? _allowedBudgetQuery;

        public BudgetsController(
            IConfiguration config,
            ICurrentUserService currentUser,
            IBudgetAppService budgetAppService)
        {
            _config = config;
            _budgetAppService = budgetAppService;
            _currentUser = currentUser;
            _errorResponse = new ErrorModelUtils();

            _allowedIncomeQuery = _config
                .GetSection("Application:Request:AllowedIncomeQuery:Order")
                .Get<string[]>();

            _allowedPaymentQuery = _config
                 .GetSection("Application:Request:AllowedPaymentQuery:Order")
                 .Get<string[]>();

            _allowedBudgetQuery = _config
                .GetSection("Application:Request:AllowedBudgetQuery:Order")
                .Get<string[]>();

            _allowedPlannedPaymentQuery = _config
                .GetSection("Application:Request:AllowedPlannedPaymentQuery:Order")
                .Get<string[]>();
        }

        /// <summary>
        /// Returns budget payments by budget guid
        /// </summary>
        /// <param name="guid">Budget unique identifier.</param>
        /// <param name="orderBy">Order by: dateUpdated, price, refund, paidFirst (optional).</param>
        /// <param name="order">Sord data by ASC or DESC (optional when orderBy is present).</param>
        /// <param name="page">Page number (optional).</param>
        /// <param name="pageSize">Page size (optional).</param>
        /// <returns>A budget payment object list.</returns>
        [SwaggerResponse(200, "Ok", typeof(GetReguralPaymentDto[]))]
        [SwaggerResponse(400, "Bad Bequest", typeof(ResponseErrorModel))]
        [SwaggerResponse(404, "Not found", typeof(ResponseErrorModel))]
        [HttpGet(ApiRoutesConfig.Budget.Payments)]
        public async Task<IActionResult> GetBudgetPayments(
            Guid guid,
            string? orderBy,
            string? order,
            int page = 1,
            int pageSize = 15)
        {

            if (!string.IsNullOrEmpty(orderBy) &&
                !_allowedPaymentQuery!.Contains(orderBy, StringComparer.OrdinalIgnoreCase))
            {
                string message = $"{_config["Application:ErrorMessages:Query"]} " +
                    $"(order by '{orderBy}' is not allowed)";
                return BadRequest(_errorResponse
                    .Create400ErrorModel(HttpContext.Request.Path, message));
            }

            var serviceStatus = await _budgetAppService
                .GetBudgetPaymentsAsync(
                    guid,
                    page,
                    pageSize,
                    orderBy,
                    order);

            if (serviceStatus.Status == Status.FORBIDDEN)
            {
                return StatusCode(
                    403,
                    _errorResponse.Create403ErrorModel(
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
        /// Returns planned playments by budget guid
        /// </summary>
        /// <param name="guid">Budget unique identifier.</param>
        /// <param name="orderBy">Order by: dateUpdated, estimated, realPrice, paidFirst (optional).</param>
        /// <param name="order">Sort data by ASC or DESC (optional when orderBy is present),</param>
        /// <param name="page">Page number (optional).</param>
        /// <param name="pageSize">Page size (optional).</param>
        [SwaggerResponse(200, "Ok", typeof(PlannedPaymentBaseDto[]))]
        [SwaggerResponse(400, "Bad Bequest", typeof(ResponseErrorModel))]
        [SwaggerResponse(404, "Not found", typeof(ResponseErrorModel))]
        [HttpGet(ApiRoutesConfig.Budget.PlannedPayments)]
        public async Task<IActionResult> GetPlannedPayments(
            Guid guid,
            string? orderBy,
            string? order,
            int page = 1,
            int pageSize = 15)
        {
            if (!string.IsNullOrEmpty(orderBy) &&
                !_allowedPlannedPaymentQuery!.Contains(orderBy, StringComparer.OrdinalIgnoreCase))
            {
                string message = $"{_config["Application:ErrorMessages:Query"]} " +
                    $"(order by '{orderBy}' is not allowed)";
                return BadRequest(_errorResponse
                    .Create400ErrorModel(HttpContext.Request.Path, message));
            }

            var serviceStatus = await _budgetAppService
                .GetBudgetPlannedPaymentsAsync(
                    guid,
                    page,
                    pageSize,
                    orderBy,
                    order);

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
        /// Returns budget incomes by budget guid
        /// </summary>
        /// <param name="guid">Budget unique identifier.</param>
        /// <param name="orderBy">Order by: dateUpdated, wage, surplusFirst (optional).</param>
        /// <param name="order">Sord data by ASC or DESC (optional when orderBy is present).</param>
        /// <param name="page">Page number (optional).</param>
        /// <param name="pageSize">PageSize number (optional).</param>
        /// <returns>A budget incomes object list.</returns>
        [SwaggerResponse(200, "Ok", typeof(GetIncomeDto[]))]
        [SwaggerResponse(400, "Bad Bequest", typeof(ResponseErrorModel))]
        [SwaggerResponse(404, "Not found", typeof(ResponseErrorModel))]
        [HttpGet(ApiRoutesConfig.Budget.Incomes)]
        public async Task<IActionResult> GetBudgetIncomes(
            Guid guid,
            string? orderBy,
            string? order,
            int page = 1,
            int pageSize = 10)
        {

            if (!string.IsNullOrEmpty(orderBy) &&
                !_allowedIncomeQuery!.Contains(orderBy, StringComparer.OrdinalIgnoreCase))
            {
                string message = $"{_config["Application:ErrorMessages:Query"]} " +
                    $"(order by '{orderBy}' is not allowed)";
                return BadRequest(_errorResponse
                    .Create400ErrorModel(HttpContext.Request.Path, message));
            }

            var serviceStatus = await _budgetAppService
                .GetBudgetIncomesAsync(
                    guid,
                    page,
                    pageSize,
                    orderBy,
                    order);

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
        /// Returns budget by guid
        /// </summary>
        /// <param name="guid">Budget unique identifier.</param>
        /// <returns>A budget incomes object.</returns>
        [SwaggerResponse(200, "Ok", typeof(GetBudgetDto))]
        [SwaggerResponse(400, "Bad Bequest", typeof(ResponseErrorModel))]
        [SwaggerResponse(404, "Not found", typeof(ResponseErrorModel))]
        [HttpGet(ApiRoutesConfig.GuidPath)]
        public async Task<IActionResult> GetBudget(Guid guid)
        {
            var serviceStatus = await _budgetAppService
                .GetBudgetAsync(guid);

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
        /// Returns budgets
        /// </summary>
        /// <param name="fromDate">Date in format dd/MM/yyyy (optional).</param>
        /// <param name="toDate">Date in format dd/MM/yyyy (optional).</param>
        /// <param name="orderBy">Order by: dateStart (optional).</param>
        /// <param name="order">Sorting data by ASC or DESC (optional when orderBy is present).</param>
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
            string? order,
            int page = 1,
            int pageSize = 12)
        {
            if (!string.IsNullOrEmpty(orderBy) &&
                !_allowedBudgetQuery!.Contains(orderBy, StringComparer.OrdinalIgnoreCase))
            {
                string message = $"{_config["Application:ErrorMessages:Query"]} " +
                    $"(order by '{orderBy}' is not allowed)";
                return BadRequest(_errorResponse
                    .Create400ErrorModel(HttpContext.Request.Path, message));
            }

            var serviceStatus = await _budgetAppService
                .GetBudgetsAsync(
                    page,
                    pageSize,
                    fromDate,
                    toDate,
                    orderBy,
                    order);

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
        /// Creates income in budget
        /// </summary>
        /// <param name="guid">Budget id.</param>
        /// <param name="incomeDto">Income data.</param>
        /// <returns>An id of created entity.</returns>
        [SwaggerResponse(200, "Ok", typeof(ReturnGuidDto))]
        [SwaggerResponse(400, "Bad Bequest", typeof(ResponseErrorModel))]
        [SwaggerResponse(404, "Not found", typeof(ResponseErrorModel))]
        [SwaggerResponse(422, "Unprocessable Entity", typeof(ResponseErrorModel))]
        [HttpPost(ApiRoutesConfig.Budget.Income)]
        public async Task<IActionResult> CreateBudgetIncome(
            Guid guid,
            PostIncomeDto incomeDto)
        {
            var serviceStatus = await _budgetAppService
                .CreateBudgetIncomeAsync(
                    guid,
                    incomeDto,
                    _currentUser.UserId);

            if (serviceStatus.Status == Status.NOT_FOUND)
            {
                return NotFound(_errorResponse.Create404ErrorModel(
                    HttpContext.Request.Path));
            }

            if (serviceStatus.Status == Status.VALIDATION_FAILURE)
            {
                return UnprocessableEntity(_errorResponse
                    .Create422ErrorModel(
                        HttpContext.Request.Path,
                        _config["Application:ErrorMessages:Model"]));
            }

            if (serviceStatus.Status != Status.SUCCESS)
            {
                return StatusCode(
                    512,
                    _errorResponse.Create512ErrorModel(HttpContext.Request.Path));
            }

            return Ok(new ReturnGuidDto
            {
                Id = serviceStatus.Result
            });
        }

        /// <summary>
        /// Creates payment in budget
        /// </summary>
        /// <param name="guid">Budget id.</param>
        /// <param name="paymentDto">Payment data.</param>
        /// <returns>An id of created entity.</returns>
        [SwaggerResponse(200, "Ok", typeof(ReturnGuidDto))]
        [SwaggerResponse(400, "Bad Bequest", typeof(ResponseErrorModel))]
        [SwaggerResponse(404, "Not found", typeof(ResponseErrorModel))]
        [SwaggerResponse(422, "Unprocessable Entity", typeof(ResponseErrorModel))]
        [HttpPost(ApiRoutesConfig.Budget.Payment)]
        public async Task<IActionResult> CreateBudgetPayment(
            Guid guid,
            PostReguralPaymentDto paymentDto)
        {
            var serviceStatus = await _budgetAppService
                .CreateBudgetPaymentAsync(
                    guid,
                    paymentDto,
                    _currentUser.UserId);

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

            return Ok(new ReturnGuidDto
            {
                Id = serviceStatus.Result
            });
        }

        /// <summary>
        /// Creates planned payment in budget
        /// </summary>
        /// <param name="guid">Budget id.</param>
        /// <param name="plannedPaymentDto">Planned payment data.</param>
        /// <returns>An id of created entity.</returns>
        [SwaggerResponse(200, "Ok", typeof(ReturnGuidDto))]
        [SwaggerResponse(400, "Bad Bequest", typeof(ResponseErrorModel))]
        [SwaggerResponse(404, "Not found", typeof(ResponseErrorModel))]
        [SwaggerResponse(422, "Unprocessable Entity", typeof(ResponseErrorModel))]
        [HttpPost(ApiRoutesConfig.Budget.PlannedPayments)]
        public async Task<IActionResult> CreateBudgetPlannedPayment(
            Guid guid,
            PostPlannedPaymentDto plannedPaymentDto)
        {
            var serviceStatuts = await _budgetAppService
                .CreateBudgetPlannedPaymentAsync(
                    guid,
                    plannedPaymentDto,
                    _currentUser.UserId);

            if (serviceStatuts.Status == Status.NOT_FOUND)
            {
                return NotFound(_errorResponse
                    .Create404ErrorModel(HttpContext.Request.Path));
            }

            if (serviceStatuts.Status != Status.SUCCESS)
            {
                return StatusCode(
                    512,
                    _errorResponse.Create512ErrorModel(HttpContext.Request.Path));
            }

            return Ok(new ReturnGuidDto
            {
                Id = serviceStatuts.Result
            });
        }

        /// <summary>
        /// Creates budget
        /// </summary>
        /// <param name="budgetDate">Budget date (dd/MMM/yyyy).</param>
        /// <returns>An id of created entity.</returns>
        [SwaggerResponse(200, "Ok", typeof(ReturnGuidDto))]
        [SwaggerResponse(400, "Bad Bequest", typeof(ResponseErrorModel))]
        [SwaggerResponse(409, "Conflict", typeof(ResponseErrorModel))]
        [HttpPost]
        public async Task<IActionResult> CreateBudget([Required] string budgetDate)
        {
            var parsedBudgetDate = ParameterUtils.ParseDate(budgetDate);
            if (!parsedBudgetDate.HasValue)
            {
                string message = $"{_config["Application:ErrorMessages:Query"]} (date)";
                return BadRequest(_errorResponse.Create400ErrorModel(
                    HttpContext.Request.Path,
                    message));
            }

            var serviceStatus = await _budgetAppService
                .CreateBudgetAsync(
                    parsedBudgetDate.Value,
                    _currentUser.UserId);

            if (serviceStatus.Status == Status.NOT_FOUND)
            {
                return NotFound(_errorResponse.Create404ErrorModel(
                    HttpContext.Request.Path));
            }

            if (serviceStatus.Status == Status.CONFLICT)
            {
                return Conflict(_errorResponse.Create409ErrorModel(
                    HttpContext.Request.Path,
                    _config["Application:ErrorMessages:Conflict"]));
            }

            if (serviceStatus.Status != Status.SUCCESS)
            {
                return StatusCode(
                    512,
                    _errorResponse.Create512ErrorModel(HttpContext.Request.Path));
            }

            return Ok(new ReturnGuidDto
            {
                Id = serviceStatus.Result
            });
        }

        /// <summary>
        /// Updates income by guid
        /// </summary>
        /// <param name="guid">Budget unique identifier.</param>
        /// <param name="budgetDto">Budget data.</param>
        [SwaggerResponse(204, "No Content")]
        [SwaggerResponse(400, "Bad Bequest", typeof(ResponseErrorModel))]
        [SwaggerResponse(404, "Not found", typeof(ResponseErrorModel))]
        [SwaggerResponse(422, "Unprocessable Entity", typeof(ResponseErrorModel))]
        [HttpPut(ApiRoutesConfig.GuidPath)]
        public async Task<IActionResult> UpdateBudget(
        Guid guid,
        PutBudgetDto budgetDto)
        {
            var serviceStatus = await _budgetAppService
                .UpdateBudgetAsync(
                    guid,
                    budgetDto);

            if (serviceStatus.Status == Status.NOT_FOUND)
            {
                return NotFound(_errorResponse
                    .Create404ErrorModel(HttpContext.Request.Path));
            }

            if (serviceStatus.Status == Status.VALIDATION_FAILURE)
            {
                return UnprocessableEntity(
                    _errorResponse.Create422ErrorModel(
                        HttpContext.Request.Path,
                        _config["Application:ErrorMessages:Model"])
                    );
            }

            if (serviceStatus.Status != Status.SUCCESS)
            {
                return StatusCode(
                    512,
                    _errorResponse.Create512ErrorModel(HttpContext.Request.Path));
            }

            return NoContent();
        }

        /// <summary>
        /// Deletes budget by guid
        /// </summary>
        /// <param name="guid">Budget guid.</param>
        [SwaggerResponse(204, "No Content")]
        [SwaggerResponse(400, "Bad Bequest", typeof(ResponseErrorModel))]
        [SwaggerResponse(404, "Not found", typeof(ResponseErrorModel))]
        [HttpDelete(ApiRoutesConfig.GuidPath)]
        public async Task<IActionResult> DeleteBudget(Guid guid)
        {
            var serviceStatus = await _budgetAppService
                .DeleteBudgetAsync(guid);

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

            return NoContent();
        }
    }
}
