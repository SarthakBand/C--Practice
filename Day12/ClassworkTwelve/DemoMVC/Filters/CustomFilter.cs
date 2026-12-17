using Microsoft.AspNetCore.Mvc.Filters;
using DemoMVC.Loggers;
namespace DemoMVC.Filters
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = true)]
    public class CustomFilter : Attribute, IActionFilter, IResultFilter
    {
        public void OnActionExecuted(ActionExecutedContext context)
        {
            Logger.CurrentLogger.Log(context.HttpContext.Request.Path + "  ::  " + context.HttpContext.Request.Method + "  ::  " + context.HttpContext.Response.StatusCode.ToString() + " EXECUTED ! ");
        }

        public void OnActionExecuting(ActionExecutingContext context)
        {
            Logger.CurrentLogger.Log(context.HttpContext.Request.Path + "  ::  " + context.HttpContext.Request.Method + "  ::  " + context.HttpContext.Response.StatusCode.ToString() + " IS ABOUT TO EXECUTE ! ");
        }

        public void OnResultExecuted(ResultExecutedContext context)
        {
            Logger.CurrentLogger.Log(context.HttpContext.Request.Path + "  ::  " + context.HttpContext.Request.Method + "  ::  " + context.HttpContext.Response.StatusCode.ToString() + " RESULT EXECUTED ! ");
        }

        public void OnResultExecuting(ResultExecutingContext context)
        {
            Logger.CurrentLogger.Log(context.HttpContext.Request.Path + "  ::  " + context.HttpContext.Request.Method + "  ::  " + context.HttpContext.Response.StatusCode.ToString() + " RESULT IS ABOUT TO EXECUTE ! ");
        }
    }

    //[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = true)]
    //public class MyFilter :Attribute, IActionFilter
    //{
    //    public void OnActionExecuted(ActionExecutedContext context)
    //    {

    //    }

    //    public void OnActionExecuting(ActionExecutingContext context)
    //    {

    //    }
    //}
}
