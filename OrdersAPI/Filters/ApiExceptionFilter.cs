using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using OrdersAPI.Services;

namespace OrdersAPI.Filters
{
    public class ApiExceptionFilter : IExceptionFilter
    {
        public void OnException(ExceptionContext context)
        {
            var (statusCode, title) = context.Exception switch
            {
                InvalidOperationException => (StatusCodes.Status400BadRequest, "Invalid order"),
                OrderNotFoundException => (StatusCodes.Status404NotFound, "Order not found"),
                _ => (StatusCodes.Status500InternalServerError, "Unexpected error")
            };

            context.Result = new ObjectResult(new ProblemDetails
            {
                Status = statusCode,
                Title = title,
                Detail = context.Exception.Message
            })
            {
                StatusCode = statusCode
            };

            context.ExceptionHandled = true;
        }

    }
}
