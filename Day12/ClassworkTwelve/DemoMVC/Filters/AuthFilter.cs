using Microsoft.AspNetCore.Mvc.Filters;

namespace DemoMVC.Filters
{
    public class AuthFilter : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            // Here we are trying to check 
            // if we have a session object associated with the user
            // and whether the session object has IsLogged = true as key/value pair?

            if (context.HttpContext.Session.GetString("IsLogged") == null)
            {
                context.HttpContext.Response.Redirect("/Login/SignIn");
            }
        }
    }
}
