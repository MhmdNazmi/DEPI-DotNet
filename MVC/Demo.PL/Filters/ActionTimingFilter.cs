using Microsoft.AspNetCore.Mvc.Filters;
using System.Diagnostics;

namespace Demo.PL.Filters
{
    public sealed class ActionTimingFilter(ILogger<ActionTimingFilter> logger) : IAsyncActionFilter
    {
        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var stopwatch = Stopwatch.StartNew();
            await next();
            stopwatch.Stop();
            logger.LogInformation("{Controller}.{Action} completed in {ElapsedMilliseconds} ms with status {StatusCode}",
                context.RouteData.Values["controller"],
                context.RouteData.Values["action"],
                stopwatch.ElapsedMilliseconds,
                context.HttpContext.Response.StatusCode);
        }
    }
}
