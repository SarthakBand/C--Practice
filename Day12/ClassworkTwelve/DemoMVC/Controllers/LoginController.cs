using Microsoft.AspNetCore.Mvc;
using DemoMVC.Models;
namespace DemoMVC.Controllers
{
    public class LoginController : Controller
    {
        [HttpGet]
        public IActionResult SignIn()
        {
            return View();
        }

        [HttpPost]
        public IActionResult SignIn(User user)
        {
            if(user.UserName == "abc" && user.Password == "abc123")
            {
                HttpContext.Session.SetString("IsLogged", "true");
                return Redirect("/Home/Index");
            }
            else
            {
                return View();
            }
        }

        public IActionResult SignOut()
        {
            HttpContext.Session.Remove("IsLogged");
            return Redirect("/Login/SignIn");
        }
    }
}
