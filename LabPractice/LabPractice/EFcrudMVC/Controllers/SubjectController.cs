using EFcrudMVC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EFcrudMVC.Controllers
{
    public class SubjectController : Controller
    {
        private readonly KDataContext _dbContext;

        public SubjectController(KDataContext dbContext)
        {
            _dbContext = dbContext;
        }
        public IActionResult Index()
        {
            var subjects = _dbContext.Subjects.Include("Trainers").ToList();

            return View(subjects);
        }
    }
}
