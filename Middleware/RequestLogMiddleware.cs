using System.Diagnostics;

namespace ParcelTrack.Middleware
{
    public class RequestLogMiddleware
    {
        private readonly RequestDelegate _next;

        public RequestLogMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // Going IN: 
            string id = Guid.NewGuid().ToString().Substring(0, 8);
            context.Response.Headers["X-Request-Id"] = id;
            Stopwatch timer = Stopwatch.StartNew();

            await _next(context);  

            // Going OUT:
            timer.Stop();
            Console.WriteLine($"[{id}] {context.Request.Method} {context.Request.Path} -> {context.Response.StatusCode} in {timer.ElapsedMilliseconds} ms");
        }
    }
}