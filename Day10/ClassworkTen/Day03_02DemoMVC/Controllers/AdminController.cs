using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Day03_02DemoMVC.Controllers
{
    public class AdminController : Controller
    {
        public IActionResult Show()
        {
            //return new ContentResult() { ContentType = "text/plain", Content="Hello!" };

            return new JsonResult(new { No = 1, Name ="abc"});
        }

    }
}
