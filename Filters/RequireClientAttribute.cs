using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace ParcelTrack.Filters
{
    public class RequireClientAttribute : ActionFilterAttribute
    {
        // BEFORE the action
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            string client = context.HttpContext.Request.Headers["X-Client"].ToString();
            if (string.IsNullOrWhiteSpace(client))
            {
                
                context.Result = new BadRequestObjectResult(
                    new { message = "Say which program is calling: add an X-Client header" });
                return;
            }

            string action = context.ActionDescriptor.RouteValues["action"] ?? "";
            Console.WriteLine($"X-Client: {client} -> {action}");
        }

        // AFTER the action
        public override void OnActionExecuted(ActionExecutedContext context)
        {
            if (context.Canceled)
            {
                return;   
            }
            string action = context.ActionDescriptor.RouteValues["action"] ?? "";
            Console.WriteLine($"{action} finished");
        }
    }
}