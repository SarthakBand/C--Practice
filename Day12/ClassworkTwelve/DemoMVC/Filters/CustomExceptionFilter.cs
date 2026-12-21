using Microsoft.AspNetCore.Diagnostics;
using DemoMVC.Loggers;
namespace DemoMVC.Filters
{
    public class CustomExceptionFilter : IExceptionHandler
    {
        public ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            Logger.CurrentLogger.Log(" Error : " + exception.Message);
            Logger.CurrentLogger.Log(" Stack Trace : " + exception.StackTrace);

            httpContext.Response.Redirect("/Error/Handle");

            return new ValueTask<bool>();
        }
    }
}
