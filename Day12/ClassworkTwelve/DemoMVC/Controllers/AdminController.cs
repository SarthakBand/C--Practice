using Microsoft.AspNetCore.Mvc;

namespace DemoMVC.Controllers
{
    public class AdminController : BaseController
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
