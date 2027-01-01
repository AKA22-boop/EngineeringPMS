
using Microsoft.AspNetCore.Mvc.Filters;
using System.Security.Claims;


namespace EngineeringPMS.Presentation.Filters
{
    public class AuditActionFilter : IAsyncActionFilter
    {
        private readonly ILogger<AuditActionFilter> _logger;

        public AuditActionFilter(ILogger<AuditActionFilter> logger)
        {
            _logger = logger;
        }

        public async Task OnActionExecutionAsync(
            ActionExecutingContext context,
            ActionExecutionDelegate next)
        {
            var controllerName =
                context.RouteData.Values["controller"]?.ToString();

            var actionName =
                context.RouteData.Values["action"]?.ToString();

            var userName =
                context.HttpContext.User.FindFirst(ClaimTypes.Name)?.Value?? "Anonymous";

            var method = context.HttpContext.Request.Method;

            var path = context.HttpContext.Request.Path;

            var startedAt = DateTime.UtcNow;

            var executedContext = await next();

            var elapsed = DateTime.UtcNow - startedAt;

            _logger.LogInformation(
                "Audit: User={UserName}, Method={Method}, Path={Path}, Controller={Controller}, Action={Action}, Result={Result}, StatusCode={StatusCode}, Duration={Duration}ms",
                userName,
                method,
                path,
                controllerName,
                actionName,
                executedContext.Result?.GetType().Name ?? "NoResult",
                executedContext.HttpContext.Response.StatusCode,
                elapsed.TotalMilliseconds);
        }
    }
}
