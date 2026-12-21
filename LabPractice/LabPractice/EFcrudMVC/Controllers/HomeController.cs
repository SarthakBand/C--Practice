using EFcrudMVC.Models;
using Microsoft.AspNetCore.Mvc;

namespace EFcrudMVC.Controllers
{
    public class HomeController : Controller
    {
        private readonly KDataContext _dbContext;

        public HomeController(KDataContext dbContext)
        {
            _dbContext = dbContext;
        }
        public IActionResult Index()
        {
            var emps = _dbContext.Emps.ToList();
            return View(emps);
        }

        public IActionResult Create()
        {
            return View();
        }

        public IActionResult AfterCreate(Emp emp)
        {
            _dbContext.Emps.Add(emp);
            _dbContext.SaveChanges();

            return Redirect("/Home/Index");
        }

        public IActionResult Edit(int? id)
        {
            Emp? empToBeEdited = _dbContext.Emps.Find(id);

            if(empToBeEdited == null)
            {
                return NotFound();
            }

            return View(empToBeEdited);
        }

        public IActionResult AfterEdit(Emp empUpdated)
        {
            Emp? empToBeUpdated = _dbContext.Emps.Find(empUpdated.No);

            if(empToBeUpdated == null)
            {
                return NotFound();
            }

            empToBeUpdated.Name = empUpdated.Name;
            empToBeUpdated.Address = empUpdated.Address;
            _dbContext.SaveChanges();

            return Redirect("/Home/Index");
        }

        public IActionResult Delete(int? id)
        {
            Emp? empToBeDeleted = _dbContext.Emps.Find(id);

            if(empToBeDeleted == null)
            {
                return NotFound();
            }

            _dbContext.Emps.Remove(empToBeDeleted);
            _dbContext.SaveChanges();

            return Redirect("/Home/Index");
        }
    }
}
