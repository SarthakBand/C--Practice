using DemoMVC.Filters;
using DemoMVC.Loggers;
using DemoMVC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace DemoMVC.Controllers
{
    public class HomeController : BaseController
    {
        #region Different Return Types / ActionResults
        //public IActionResult Index()
        //{
        //    return View();
        //}

        //public IActionResult GetData()
        //{
        //    return new ContentResult() { Content = "Hola Amigos", ContentType = "text/plain" };
        //}

        //public IActionResult GetJSON()
        //{
        //    List<Emp> emps = new List<Emp>()
        //    {
        //      new Emp(){ No  = 1, Name = "Mahendra", Address = "Ranchi"},
        //      new Emp(){ No  = 2, Name = "Virat", Address = "Delhi"},
        //      new Emp(){ No  = 3, Name = "Rohit", Address = "Mumbai"}
        //    };
        //    return new JsonResult(emps);
        //}
        #endregion

        #region Code for Action Filter Written in HomeController 
        //public override void OnActionExecuting(ActionExecutingContext context)
        //{
        //    Logger.CurrentLogger.Log(context.HttpContext.Request.Path + "   is about to execute");
        //}

        //public override void OnActionExecuted(ActionExecutedContext  context)
        //{
        //    Logger.CurrentLogger.Log(context.HttpContext.Request.Path + "  executed!");
        //}

        #endregion


        //[CustomFilter] --> This is moved to class and later to the base class !
        [AuthFilter]
        public IActionResult Index()
        {
            return View("Index", "This is some model data as of now string");
        }

        //[CustomFilter] --> This is moved to class and later to the base class !
        public IActionResult About()
        {
            return View();
        }
    }
}
