using Microsoft.AspNetCore.Mvc;
using WebApp.Models;

namespace WebApp.Controllers
{
    public class HomeController : Controller
    {
        KdbContext dbContext = new KdbContext();
        public IActionResult Index()
        {
            return View(dbContext.Emps.ToList());
        }

        public IActionResult Create()
        {
            return View();
        }

        public IActionResult AfterCreate(Emp emp)
        {
            dbContext.Emps.Add(emp);
            dbContext.SaveChanges();
            return Redirect("/Home/Index");
        }

        public IActionResult Edit(int? id)
        {
            Emp emp = dbContext.Emps.Find(id);
            return View(emp);
        }

        public IActionResult AfterEdit(Emp empUpdated)
        {
            Emp empToBeUpdated = dbContext.Emps.Find(empUpdated.No);
            empToBeUpdated.Name = empUpdated.Name;
            empToBeUpdated.Address = empUpdated.Address;

            dbContext.SaveChanges();
            return Redirect("/Home/Index");
        }

        public IActionResult Delete(int? id)
        {
            Emp empToBeDeleted = dbContext.Emps.Find(id);
            dbContext.Remove(empToBeDeleted);
            dbContext.SaveChanges();

            return Redirect("/Home/Index");
        }
    }
}
