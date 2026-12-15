using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Day03_02DemoMVC.Controllers
{
    public class HomeController : Controller
    {

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            base.OnActionExecuting(context);
        }

        public IActionResult Index()
        {
            return View("abc");
        }

    }
}
//namespace Day03_02DemoMVC.Controllers.English
//{
//    public class HomeController : Controller
//    {
//        public IActionResult Index()
//        {
//            return View();
//        }
//    }
//}

//namespace Day03_02DemoMVC.Controllers.French
//{
//    public class HomeController : Controller
//    {
//        public IActionResult Index()
//        {
//            return View();
//        }
//    }
//}
//public class MyOwnControllerFactory : IControllerFactory
//{
//    public object CreateController(ControllerContext context)
//    {
//        var defaultLanguage = context.HttpContext.Request.Headers.AcceptLanguage;
//        if (defaultLanguage == "en-us")
//        {
//            return new Day03_02DemoMVC.Controllers.English.HomeController();
//        }
//        else
//        {
//            return new Day03_02DemoMVC.Controllers.French.HomeController();
//        }
//        //throw new NotImplementedException();
//    }

//    public void ReleaseController(ControllerContext context, object controller)
//    {
//        throw new NotImplementedException();
//    }
//}
