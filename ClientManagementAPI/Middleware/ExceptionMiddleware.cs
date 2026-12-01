namespace ClientManagementAPI.Middleware
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionMiddleware> _logger;

        public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsyncz(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex, "An unhandled exception has occurred while processing the request. {Method} {Path}", context.Request.Method, context.Request.Path);
            
            if(context.Response.HasStarted)
                {
                throw;
                }
                context.Response.Clear();
                context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                context.Response.ContentType = "application/json";
                var responce = new { message = "An unexpected error occurred. Please try again later." };

                await context.Response.WriteAsJsonAsync(responce);
            }
        }
    }
}
