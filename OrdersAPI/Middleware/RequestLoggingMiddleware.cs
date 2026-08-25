namespace OrdersAPI.Middleware
{
    public class RequestLoggingMiddleware
    {


        private readonly RequestDelegate _next;

        public RequestLoggingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var start = DateTime.UtcNow;

            await _next(context);

            var elapsedMs = (DateTime.UtcNow - start).TotalMilliseconds;
            context.Response.Headers["X-Request-Duration-Ms"] = elapsedMs.ToString("F0");
        }
    }
}
