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
    public class CategoriesController : ControllerBase
    {
        private readonly IConfiguration _config;
        private readonly ICategoryAppService _categoryAppService;
        private readonly ICurrentUserService _currentUser;

        private readonly ErrorModelUtils _errorResponse;
        private readonly string[]? _allowedPaymentCategoryTypesQuery;
        private readonly string[]? _allowedPaymentCategoryOrderQuery;
        private readonly string[]? _allowedIncomeCategoryOrderQuery;

        public CategoriesController(
            IConfiguration config,
            ICategoryAppService categoryAppService,
            ICurrentUserService currentUser)
        {
            _config = config;
            _categoryAppService = categoryAppService;
            _currentUser = currentUser;
            _errorResponse = new ErrorModelUtils();

            _allowedPaymentCategoryTypesQuery = _config
                .GetSection("Application:Request:AllowedPaymentCategoryQuery:Types")
                .Get<string[]>();
            _allowedPaymentCategoryOrderQuery = _config
                .GetSection("Application:Request:AllowedPaymentCategoryQuery:Order")
                .Get<string[]>();

            _allowedIncomeCategoryOrderQuery = _config
                .GetSection("Application:Request:AllowedIncomeCategoryQuery:Order")
                .Get<string[]>();
        }

        /// <summary>
        /// Returns payment categories by type
        /// </summary>
        /// <param name="type">Payment category type: needs, wants, savings (required).</param>
        /// <param name="orderBy">Order by: dateUpdated, name (optional).</param>
        /// <param name="order">Sort data by ASC or DESC (optional when orderBy is present).</param>
        /// <param name="page">Page number (optional).</param>
        /// <param name="pageSize">PageSize number (optional).</param>
        /// <returns>A payment categories object list.</returns>
        [SwaggerResponse(200, "Ok", typeof(GetPaymentCategoryDto[]))]
        [SwaggerResponse(400, "Bad Bequest", typeof(ResponseErrorModel))]
        [SwaggerResponse(404, "Not found", typeof(ResponseErrorModel))]
        [HttpGet(ApiRoutesConfig.Category.Payment)]
        public async Task<IActionResult> GetPaymentCategories(
            [Required] string type,
            string? orderBy,
            string? order,
            int page = 1,
            int pageSize = 15)
        {

            if (!string.IsNullOrEmpty(type) &&
                !_allowedPaymentCategoryTypesQuery!.Contains(type, StringComparer.OrdinalIgnoreCase))
            {
                string message = $"{_config["Application:ErrorMessages:Query"]} " +
                    $"(type '{type}' is not allowed)";
                return BadRequest(_errorResponse
                    .Create400ErrorModel(HttpContext.Request.Path, message));
            }

            if (!string.IsNullOrEmpty(orderBy) &&
                !_allowedPaymentCategoryOrderQuery!.Contains(orderBy, StringComparer.OrdinalIgnoreCase))
            {
                string message = $"{_config["Application:ErrorMessages:Query"]} " +
                    $"(order by '{orderBy}' is not allowed)";
                return BadRequest(_errorResponse
                    .Create400ErrorModel(HttpContext.Request.Path, message));
            }

            var serviceStatus = await _categoryAppService
                 .GetPaymentCategoriesAsync(
                     type,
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
        /// Creates payment category
        /// </summary>
        /// <param name="paymentCategoryDto">Payment category data (exactly one true flag).</param>
        /// <returns>Created object guid.</returns>
        [SwaggerResponse(200, "Ok", typeof(ReturnGuidDto))]
        [SwaggerResponse(400, "Bad Request", typeof(ResponseErrorModel))]
        [SwaggerResponse(422, "Unprocessable Entity", typeof(ResponseErrorModel))]
        [HttpPost(ApiRoutesConfig.Category.Payment)]
        public async Task<IActionResult> CreatePaymentCategory(PostPaymentCategoryDto paymentCategoryDto)
        {

            var serviceStatus = await _categoryAppService
                .CreatePaymentCategoryAsync(
                    paymentCategoryDto,
                    _currentUser.UserId);

            if (serviceStatus.Status == Status.VALIDATION_FAILURE)
            {
                return UnprocessableEntity(_errorResponse.Create422ErrorModel(
                    HttpContext.Request.Path,
                    _config["Application:ErrorMessages:Model"] + serviceStatus.Message));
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
        /// Updates payment category
        /// </summary>
        /// <param name="guid">Payment category guid.</param>
        /// <param name="paymentCategoryDto">Payment category data.</param>
        [SwaggerResponse(204, "No Content")]
        [SwaggerResponse(400, "Bad Bequest", typeof(ResponseErrorModel))]
        [SwaggerResponse(404, "Not found", typeof(ResponseErrorModel))]
        [SwaggerResponse(422, "Unprocessable Entity", typeof(ResponseErrorModel))]
        [HttpPut(ApiRoutesConfig.Category.PaymentGuid)]
        public async Task<IActionResult> UpdatePaymentCategory(
            Guid guid,
            PutPaymentCategoryDto paymentCategoryDto)
        {
            var serviceStatus = await _categoryAppService
                .UpdatePaymentCategoryAsync(
                    guid,
                    paymentCategoryDto);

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
                        _config["Application:ErrorMessages:Model"] + serviceStatus.Message));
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
        /// Deletes payment category 
        /// </summary>
        /// <param name="guid">Payment category guid.</param>
        [SwaggerResponse(204, "No Content")]
        [SwaggerResponse(400, "Bad Bequest", typeof(ResponseErrorModel))]
        [SwaggerResponse(404, "Not found", typeof(ResponseErrorModel))]
        [HttpDelete(ApiRoutesConfig.Category.PaymentGuid)]
        public async Task<IActionResult> DeletePaymentCategory(Guid guid)
        {
            var serviceStatus = await _categoryAppService
                .DeletePaymentCategoryAsync(guid);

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

        /// <summary>
        /// Returns income categories
        /// </summary>
        /// <param name="orderBy">Order by: dateUpdated, name (optional).</param>
        /// <param name="order">Sort data by ASC or DESC (optional when orderBy is present).</param>
        /// <param name="page">Page number (optional).</param>
        /// <param name="pageSize">PageSize number (optional).</param>
        /// <returns>A income categories object list.</returns>
        [SwaggerResponse(200, "Ok", typeof(GetPaymentCategoryDto[]))]
        [SwaggerResponse(400, "Bad Bequest", typeof(ResponseErrorModel))]
        [SwaggerResponse(404, "Not found", typeof(ResponseErrorModel))]
        [HttpGet(ApiRoutesConfig.Category.Income)]
        public async Task<IActionResult> GetIncomeCategories(
            string? orderBy,
            string? order,
            int page = 1,
            int pageSize = 15)
        {
            if (!string.IsNullOrEmpty(orderBy) &&
                !_allowedIncomeCategoryOrderQuery!.Contains(orderBy, StringComparer.OrdinalIgnoreCase))
            {
                string message = $"{_config["Application:ErrorMessages:Query"]} " +
                    $"(order by '{orderBy}' is not allowed)";
                return BadRequest(_errorResponse
                    .Create400ErrorModel(HttpContext.Request.Path, message));
            }

            var serviceStatus = await _categoryAppService
             .GetIncomeCategoriesAsync(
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
        /// Creates income category
        /// </summary>
        /// <param name="incomeCategoryDto">Income category data</param>
        [SwaggerResponse(200, "Ok", typeof(ReturnGuidDto))]
        [SwaggerResponse(400, "Bad Request", typeof(ResponseErrorModel))]
        [SwaggerResponse(422, "Unprocessable Entity", typeof(ResponseErrorModel))]
        [HttpPost(ApiRoutesConfig.Category.Income)]
        public async Task<IActionResult> CreateIncomeCategory(PostIncomeCategoryDto incomeCategoryDto)
        {
            var serviceStatus = await _categoryAppService
            .CreateIncomeCategoryAsync(
                incomeCategoryDto,
                _currentUser.UserId);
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
        /// Updates income category
        /// </summary>
        /// <param name="guid">Income category guid.</param>
        /// <param name="incomeCategoryDto">Income category data.</param>
        [SwaggerResponse(204, "No Content")]
        [SwaggerResponse(400, "Bad Bequest", typeof(ResponseErrorModel))]
        [SwaggerResponse(404, "Not found", typeof(ResponseErrorModel))]
        [SwaggerResponse(422, "Unprocessable Entity", typeof(ResponseErrorModel))]
        [HttpPut(ApiRoutesConfig.Category.IncomeGuid)]
        public async Task<IActionResult> UpdateIncomeCategory(
            Guid guid,
            PutIncomeCategoryDto incomeCategoryDto)
        {
            var serviceStatus = await _categoryAppService
                .UpdateIncomeCategoryAsync(
                    guid,
                    incomeCategoryDto);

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

        [HttpDelete(ApiRoutesConfig.Category.IncomeGuid)]
        public async Task<IActionResult> DeleteIncomeCategory(Guid guid)
        {
            var serviceStatus = await _categoryAppService
                .DeleteIncomeCategoryAsync(guid);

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
