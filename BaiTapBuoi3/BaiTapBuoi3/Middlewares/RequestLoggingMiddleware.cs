namespace BaiTapBuoi3.Middlewares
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
            var time = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            var method = context.Request.Method;
            var path = context.Request.Path.Value ?? string.Empty;

            Console.WriteLine($"[{time}] Method: {method} - Path: {path}");

            if (path.Equals("/Book/Detail/0", StringComparison.OrdinalIgnoreCase)
                || path.Equals("/Book/Detail/-1", StringComparison.OrdinalIgnoreCase))
            {
                context.Response.StatusCode = StatusCodes.Status400BadRequest;
                await context.Response.WriteAsync("Book id không hợp lệ");
                return;
            }

            await _next(context);

            Console.WriteLine($"Status Code: {context.Response.StatusCode}");
        }
    }
}
