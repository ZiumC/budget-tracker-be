using BudgetTracker.Configurations.RequestConfig;
using BudgetTracker.Infrastructure.Requests.Utils;
using BudgetTracker.Models.Dtos;
using BudgetTracker.Models.ErrorModels;
using BudgetTracker.Services.BusinessServices;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace BudgetTracker.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentsController : ControllerBase
    {
        private readonly IConfiguration _config;
        private readonly IPaymentBusinessService _paymentBusinessService;
        private readonly ErrorModelUtils _errorResponse;

        public PaymentsController(
            IConfiguration config,
            IPaymentBusinessService paymentBusinessService)
        {
            _config = config;
            _paymentBusinessService = paymentBusinessService;
            _errorResponse = new ErrorModelUtils();
        }

        /// <summary>
        /// Returns payment by guid
        /// </summary>
        /// <param name="guid">Budget unique identifier.</param>
        /// <returns>A payment object.</returns>
        [SwaggerResponse(200, "Ok", typeof(GetReguralPaymentDto))]
        [SwaggerResponse(400, "Bad Bequest", typeof(ResponseErrorModel))]
        [SwaggerResponse(404, "Not found", typeof(ResponseErrorModel))]
        [HttpGet(ApiRoutesConfig.GuidPath)]
        public async Task<IActionResult> GetPayment(Guid guid)
        {
            var paymentDto = await _paymentBusinessService
                .GetPaymentAsync(guid);
            if (paymentDto == null)
            {
                return NotFound(_errorResponse
                    .Create404ErrorModel(HttpContext.Request.Path));
            }

            return Ok(paymentDto);
        }

        /// <summary>
        /// Updates payment by guid
        /// </summary>
        /// <param name="guid">Payment unique identifier.</param>
        /// <param name="paymentDto">Payment data.</param>
        [SwaggerResponse(204, "No Content")]
        [SwaggerResponse(400, "Bad Bequest", typeof(ResponseErrorModel))]
        [SwaggerResponse(404, "Not found", typeof(ResponseErrorModel))]
        [SwaggerResponse(422, "Unprocessable Entity", typeof(ResponseErrorModel))]
        [HttpPut(ApiRoutesConfig.GuidPath)]
        public async Task<IActionResult> UpdatePayment(Guid guid, PutReguralPaymentDto paymentDto)
        {
            bool? isUpdated = await _paymentBusinessService
                .UpdatePaymentAsync(guid, paymentDto);

            if (isUpdated == null)
            {
                return NotFound(_errorResponse
                    .Create404ErrorModel(HttpContext.Request.Path));
            }

            if (isUpdated.HasValue && !isUpdated.Value)
            {
                return UnprocessableEntity(
                    _errorResponse.Create422ErrorModel(
                        HttpContext.Request.Path,
                        _config["Application:ErrorMessages:Model"])
                    );
            }

            return NoContent();
        }

        /// <summary>
        /// Deletes payment by guid
        /// </summary>
        /// <param name="guid">Payment guid.</param>
        [SwaggerResponse(204, "No Content")]
        [SwaggerResponse(400, "Bad Bequest", typeof(ResponseErrorModel))]
        [SwaggerResponse(404, "Not found", typeof(ResponseErrorModel))]
        [HttpDelete(ApiRoutesConfig.GuidPath)]
        public async Task<IActionResult> DeletePayment(Guid guid)
        {
            bool? isDeleted = await _paymentBusinessService
                .DeletePaymentBaseWithAssignmentAsync(guid, false);

            if (isDeleted == null)
            {
                return NotFound(_errorResponse
                    .Create404ErrorModel(HttpContext.Request.Path));
            }

            if (isDeleted.HasValue && !isDeleted.Value)
            {
                return BadRequest(_errorResponse
                    .Create400ErrorModel(HttpContext.Request.Path));
            }

            return NoContent();
        }

        /// <summary>
        /// Patches payment status by guid
        /// </summary>
        /// <param name="guid">Payment guid.</param>
        /// <param name="paymentDto">Payment status data.</param>
        [SwaggerResponse(204, "No Content")]
        [SwaggerResponse(400, "Bad Bequest", typeof(ResponseErrorModel))]
        [SwaggerResponse(404, "Not found", typeof(ResponseErrorModel))]
        [HttpPatch(ApiRoutesConfig.PaymentStatusPath)]
        public async Task<IActionResult> ChangePaymentStauts(
            Guid guid,
            PaymentStatusDto paymentDto)
        {
            bool? isPatched = await _paymentBusinessService
                .PatchPaymentBaseStatusAsync(guid, paymentDto, false);

            if (isPatched == null)
            {
                return NotFound(_errorResponse
                    .Create404ErrorModel(HttpContext.Request.Path));
            }

            if (isPatched.HasValue && !isPatched.Value)
            {
                return BadRequest(_errorResponse
                    .Create400ErrorModel(HttpContext.Request.Path));
            }

            return NoContent();
        }

        /// <summary>
        /// Deletes planned payment by guid
        /// </summary>
        /// <param name="guid">Planned payment guid.</param>
        [SwaggerResponse(204, "No Content")]
        [SwaggerResponse(400, "Bad Bequest", typeof(ResponseErrorModel))]
        [SwaggerResponse(404, "Not found", typeof(ResponseErrorModel))]
        [HttpDelete(ApiRoutesConfig.PlannedPath)]
        public async Task<IActionResult> DeletePlannedPayment(Guid guid)
        {
            bool? isDeleted = await _paymentBusinessService
                .DeletePaymentBaseWithAssignmentAsync(guid, true);

            if (isDeleted == null)
            {
                return NotFound(_errorResponse
                    .Create404ErrorModel(HttpContext.Request.Path));
            }

            if (isDeleted.HasValue && !isDeleted.Value)
            {
                return BadRequest(_errorResponse
                    .Create400ErrorModel(HttpContext.Request.Path));
            }

            return NoContent();
        }

        /// <summary>
        /// Patches planned payment status by guid
        /// </summary>
        /// <param name="guid">Planned payment guid.</param>
        /// <param name="plannedPaymentDto">Payment status data.</param>
        [SwaggerResponse(204, "No Content")]
        [SwaggerResponse(400, "Bad Bequest", typeof(ResponseErrorModel))]
        [SwaggerResponse(404, "Not found", typeof(ResponseErrorModel))]
        [HttpPatch(ApiRoutesConfig.PlannedPaymentStatusPath)]
        public async Task<IActionResult> ChangePlannedPaymentStaus(
            Guid guid,
            PaymentStatusDto plannedPaymentDto)
        {
            bool? isPatched = await _paymentBusinessService
                .PatchPaymentBaseStatusAsync(guid, plannedPaymentDto, true);

            if (isPatched == null)
            {
                return NotFound(_errorResponse
                    .Create404ErrorModel(HttpContext.Request.Path));
            }

            if (isPatched.HasValue && !isPatched.Value)
            {
                return BadRequest(_errorResponse
                    .Create400ErrorModel(HttpContext.Request.Path));
            }

            return NoContent();
        }

        /// <summary>
        /// Updates planned payment by guid
        /// </summary>
        /// <param name="guid">Planned payment unique identifier.</param>
        /// <param name="plannedPaymentDto">Planned payment data.</param>
        [SwaggerResponse(204, "No Content")]
        [SwaggerResponse(400, "Bad Bequest", typeof(ResponseErrorModel))]
        [SwaggerResponse(404, "Not found", typeof(ResponseErrorModel))]
        [SwaggerResponse(422, "Unprocessable Entity", typeof(ResponseErrorModel))]
        [HttpPut(ApiRoutesConfig.PlannedPath)]
        public async Task<IActionResult> UpdatePlannedPayment(
            Guid guid,
            PutPlannedPaymentDto plannedPaymentDto)
        {
            bool? isUpdated = await _paymentBusinessService
                .UpdatePlannedPaymentAsync(guid, plannedPaymentDto);

            if (isUpdated == null)
            {
                return NotFound(_errorResponse
                    .Create404ErrorModel(HttpContext.Request.Path));
            }

            if (isUpdated.HasValue && !isUpdated.Value)
            {
                return UnprocessableEntity(
                    _errorResponse.Create422ErrorModel(
                        HttpContext.Request.Path,
                        _config["Application:ErrorMessages:Model"])
                    );
            }

            return NoContent();
        }
    }
}
