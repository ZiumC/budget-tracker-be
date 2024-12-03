using BudgetTracker.Models.ErrorModels;
using Newtonsoft.Json;
using System.Net;

namespace BudgetTracker.Infrastructure.Middlewares
{
    public class GuidValidationMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly string _parameterName;


        public GuidValidationMiddleware(RequestDelegate next)
        {
            _next = next;
            _parameterName = "guid";
        }

        public async Task InvokeAsync(HttpContext context)
        {
            if (context.Request.RouteValues.TryGetValue(_parameterName, out var routeValue))
            {
                string? guid = routeValue?.ToString();

                if (string.IsNullOrEmpty(guid) || !Guid.TryParse(guid, out _))
                {
                    context.Response.ContentType = "application/json";
                    var obj = new ResponseErrorModel
                    {
                        Title = "dupa",
                        StatusCode = 422,
                        Path = "",
                        Message = ""
                    };
                    string json = JsonConvert.SerializeObject(obj);
                    context.Response.StatusCode = StatusCodes.Status422UnprocessableEntity;
                    await context.Response.WriteAsync(json);
                    return;
                }

            }

            //var currentParh = context.Request.Path;

            //if (currentParh.HasValue && currentParh.Value.Contains("guid"))
            //{
            //    string? guid = context.Request.RouteValues["id"]?.ToString();

            //    if (string.IsNullOrEmpty(guid) || !Guid.TryParse(guid, out _))
            //    {
            //        context.Response.StatusCode = StatusCodes.Status422UnprocessableEntity;
            //        return;
            //    }
            //}

            await _next(context);
        }
    }
}
