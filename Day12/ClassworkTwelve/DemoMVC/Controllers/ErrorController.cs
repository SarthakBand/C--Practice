using Microsoft.AspNetCore.Mvc;

namespace DemoMVC.Controllers
{
    public class ErrorController : Controller
    {
        public IActionResult Handle()
        {
            return View("Error");
        }

        #region Simple Try Catch based Error Handling

        //public IActionResult Index(int? id)
        //{
        //    try
        //    {
        //        int? someNumber = 100;
        //        int? result = someNumber / id;

        //        return new ContentResult() { Content=result.ToString(), ContentType= "text/plain" };
        //    }
        //    catch (Exception ex)
        //    {
        //        return View("Error", ex);
        //    }
        //}
        #endregion

    }
}
