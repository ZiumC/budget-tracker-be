using BudgetTracker.Models.ErrorModels;

namespace BudgetTracker.Infrastructure.Requests.Utils
{
    public class ErrorModelUtils
    {
        public ResponseErrorModel Create422ErrorModel(PathString path, string? message = "")
        {
            return new ResponseErrorModel
            {
                Title = "Unprocessable Entity",
                Type = "https://datatracker.ietf.org/doc/html/rfc4918#section-11.2",
                StatusCode = StatusCodes.Status422UnprocessableEntity,
                Path = path.HasValue ? path.Value : "",
                Message = message == null ? "" : message
            };
        }

        public ResponseErrorModel Create409ErrorModel(PathString path, string? message = "")
        {
            return new ResponseErrorModel
            {
                Title = "Conflict",
                Type = "https://tools.ietf.org/html/rfc9110#section-15.5.10",
                StatusCode = StatusCodes.Status409Conflict,
                Path = path.HasValue ? path.Value : "",
                Message = message == null ? "" : message
            };
        }

        public ResponseErrorModel Create410ErrorModel(PathString path, string? message = "")
        {
            return new ResponseErrorModel
            {
                Title = "Gone",
                Type = "https://datatracker.ietf.org/doc/html/rfc9110#section-15.5.11",
                StatusCode = StatusCodes.Status410Gone,
                Path = path.HasValue ? path.Value : "",
                Message = message == null ? "" : message
            };
        }

        public ResponseErrorModel Create404ErrorModel(PathString path, string? message = "")
        {
            return new ResponseErrorModel
            {
                Title = "Not Found",
                Type = "https://datatracker.ietf.org/doc/html/rfc7231#section-6.5.4",
                StatusCode = StatusCodes.Status404NotFound,
                Path = path.HasValue ? path.Value : "",
                Message = message == null ? "" : message
            };
        }

        public ResponseErrorModel Create400ErrorModel(PathString path, string? message = "")
        {
            return new ResponseErrorModel
            {
                Title = "Bad Request",
                Type = "https://datatracker.ietf.org/doc/html/rfc7231#section-6.5.1",
                StatusCode = StatusCodes.Status400BadRequest,
                Path = path.HasValue ? path.Value : "",
                Message = message == null ? "" : message
            };
        }

        public ResponseErrorModel Create401ErrorModel(PathString path, string? message = "")
        {
            return new ResponseErrorModel
            {
                Title = "Unauthorized",
                Type = "https://datatracker.ietf.org/doc/html/rfc7235#section-3.1",
                StatusCode = StatusCodes.Status401Unauthorized,
                Path = path.HasValue ? path.Value : "",
                Message = message == null ? "" : message
            };
        }

        public ResponseErrorModel Create403ErrorModel(PathString path, string? message = "")
        {
            return new ResponseErrorModel
            {
                Title = "Forbidden",
                Type = "https://datatracker.ietf.org/doc/html/rfc7231#section-6.5.3",
                StatusCode = StatusCodes.Status403Forbidden,
                Path = path.HasValue ? path.Value : "",
                Message = message == null ? "" : message
            };
        }

        public ResponseErrorModel Create500ErrorModel(PathString path, string? message = "")
        {
            return new ResponseErrorModel
            {
                Title = "Internal ServerError",
                Type = "https://datatracker.ietf.org/doc/html/rfc7231#section-6.6.1",
                StatusCode = StatusCodes.Status500InternalServerError,
                Path = path.HasValue ? path.Value : "",
                Message = message == null ? "" : message
            };
        }

        public ResponseErrorModel Create512ErrorModel(PathString path, string? message = "")
        {
            return new ResponseErrorModel
            {
                Title = "Service Error",
                Type = "https://datatracker.ietf.org/doc/html/rfc7231#section-6.6.1",
                StatusCode = StatusCodes.Status500InternalServerError,
                Path = path.HasValue ? path.Value : "",
                Message = message == null ? "" : message
            };
        }
    }
}
