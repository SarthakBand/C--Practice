using Microsoft.AspNetCore.Mvc;
using DemoMVC.Filters;
namespace DemoMVC.Controllers
{
    [CustomFilter]
    public class BaseController : Controller
    {
    }
}
