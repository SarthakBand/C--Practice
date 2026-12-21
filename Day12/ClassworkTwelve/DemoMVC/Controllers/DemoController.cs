using Microsoft.AspNetCore.Mvc;

namespace DemoMVC.Controllers
{
    public class DemoController : Controller
    {
        public IActionResult Index(int? id)
        {
            int? someNumber = 100;
            int? result = someNumber / id;

            return new ContentResult() { Content = result.ToString(), ContentType = "text/plain" };
        }

        #region Simple Try Catch Based Error Handling
        //public IActionResult Index(int? id)
        //{
        //    try
        //    {
        //        int? someNumber = 100;
        //        int? result = someNumber / id;

        //        return new ContentResult() { Content = result.ToString(), ContentType = "text/plain" };
        //    }
        //    catch(Exception ex)
        //    {
        //        return View("Error", ex);
        //    }
        //}
        #endregion
    }
}
