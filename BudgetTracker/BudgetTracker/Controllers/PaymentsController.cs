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

namespace BudgetTracker.Controllers
{
    [Authorize(Policy = AuthorizationPolicies.EmailVerified)]
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentsController : ControllerBase
    {
        private readonly IConfiguration _config;
        private readonly IPaymentAppService _paymentAppService;
        private readonly ErrorModelUtils _errorResponse;

        public PaymentsController(
            IConfiguration config,
            IPaymentAppService paymentAppService)
        {
            _config = config;
            _paymentAppService = paymentAppService;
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
            var serviceStatus = await _paymentAppService
                .GetRegularPaymentAsync(guid);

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
            var serviceStatus = await _paymentAppService
                .UpdateRegularPaymentAsync(
                    guid,
                    paymentDto);

            if (serviceStatus.Status == Status.NOT_FOUND)
            {
                return NotFound(_errorResponse
                    .Create404ErrorModel(HttpContext.Request.Path));
            }

            if (serviceStatus.Status == Status.ENTITY_FAILURE)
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
        /// Deletes payment by guid
        /// </summary>
        /// <param name="guid">Payment guid.</param>
        [SwaggerResponse(204, "No Content")]
        [SwaggerResponse(400, "Bad Bequest", typeof(ResponseErrorModel))]
        [SwaggerResponse(404, "Not found", typeof(ResponseErrorModel))]
        [HttpDelete(ApiRoutesConfig.GuidPath)]
        public async Task<IActionResult> DeletePayment(Guid guid)
        {
            var serviceStatus = await _paymentAppService
                .DeletePaymentBaseWithAssignmentAsync(
                    guid,
                    false);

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
        /// Patches payment status by guid
        /// </summary>
        /// <param name="guid">Payment guid.</param>
        /// <param name="paymentDto">Payment status data.</param>
        [SwaggerResponse(204, "No Content")]
        [SwaggerResponse(400, "Bad Bequest", typeof(ResponseErrorModel))]
        [SwaggerResponse(404, "Not found", typeof(ResponseErrorModel))]
        [HttpPatch(ApiRoutesConfig.Payment.Status)]
        public async Task<IActionResult> ChangePaymentStauts(
            Guid guid,
            PaymentStatusDto paymentDto)
        {
            var serviceStatus = await _paymentAppService
                .PatchPaymentBaseStatusAsync(
                    guid,
                    paymentDto,
                    false);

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
        /// Deletes planned payment by guid
        /// </summary>
        /// <param name="guid">Planned payment guid.</param>
        [SwaggerResponse(204, "No Content")]
        [SwaggerResponse(400, "Bad Bequest", typeof(ResponseErrorModel))]
        [SwaggerResponse(404, "Not found", typeof(ResponseErrorModel))]
        [HttpDelete(ApiRoutesConfig.Payment.Planned)]
        public async Task<IActionResult> DeletePlannedPayment(Guid guid)
        {
            var serviceStatus = await _paymentAppService
                .DeletePaymentBaseWithAssignmentAsync(guid, true);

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
        /// Patches planned payment status by guid
        /// </summary>
        /// <param name="guid">Planned payment guid.</param>
        /// <param name="plannedPaymentDto">Payment status data.</param>
        [SwaggerResponse(204, "No Content")]
        [SwaggerResponse(400, "Bad Bequest", typeof(ResponseErrorModel))]
        [SwaggerResponse(404, "Not found", typeof(ResponseErrorModel))]
        [HttpPatch(ApiRoutesConfig.Payment.PlannedStatus)]
        public async Task<IActionResult> ChangePlannedPaymentStaus(
            Guid guid,
            PaymentStatusDto plannedPaymentDto)
        {
            var serviceStatus = await _paymentAppService
                .PatchPaymentBaseStatusAsync(
                    guid,
                    plannedPaymentDto,
                    true);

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
        /// Updates planned payment by guid
        /// </summary>
        /// <param name="guid">Planned payment unique identifier.</param>
        /// <param name="plannedPaymentDto">Planned payment data.</param>
        [SwaggerResponse(204, "No Content")]
        [SwaggerResponse(400, "Bad Bequest", typeof(ResponseErrorModel))]
        [SwaggerResponse(404, "Not found", typeof(ResponseErrorModel))]
        [SwaggerResponse(422, "Unprocessable Entity", typeof(ResponseErrorModel))]
        [HttpPut(ApiRoutesConfig.Payment.Planned)]
        public async Task<IActionResult> UpdatePlannedPayment(
            Guid guid,
            PutPlannedPaymentDto plannedPaymentDto)
        {
            var serviceStatus = await _paymentAppService
                .UpdatePlannedPaymentAsync(
                    guid,
                    plannedPaymentDto);

            if (serviceStatus.Status == Status.NOT_FOUND)
            {
                return NotFound(_errorResponse
                    .Create404ErrorModel(HttpContext.Request.Path));
            }

            if (serviceStatus.Status == Status.ENTITY_FAILURE)
            {
                return UnprocessableEntity(
                    _errorResponse.Create422ErrorModel(
                        HttpContext.Request.Path,
                        _config["Application:ErrorMessages:Model"])
                    );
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
        /// Returns payment assignment by guid
        /// </summary>
        /// <param name="guid">Payment unique identifier.</param>
        [SwaggerResponse(200, "Ok", typeof(GetPaymentAssignmentDto))]
        [SwaggerResponse(400, "Bad Bequest", typeof(ResponseErrorModel))]
        [SwaggerResponse(404, "Not found", typeof(ResponseErrorModel))]
        [HttpGet(ApiRoutesConfig.Payment.Assignment)]
        public async Task<IActionResult> GetPaymentAssignment(Guid guid)
        {
            var serviceStatus = await _paymentAppService
                .GetPaymentBaseAssignmentAsync(guid, false);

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
        /// Returns planned payment assignment by guid
        /// </summary>
        /// <param name="guid">Planned payment unique identifier.</param>
        [SwaggerResponse(200, "Ok", typeof(GetPaymentAssignmentDto))]
        [SwaggerResponse(400, "Bad Bequest", typeof(ResponseErrorModel))]
        [SwaggerResponse(404, "Not found", typeof(ResponseErrorModel))]
        [HttpGet(ApiRoutesConfig.Payment.PlannedAssignment)]
        public async Task<IActionResult> GetPlannedPaymentAssignment(Guid guid)
        {
            var serviceStatus = await _paymentAppService
                .GetPaymentBaseAssignmentAsync(guid, true);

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
    }
}
