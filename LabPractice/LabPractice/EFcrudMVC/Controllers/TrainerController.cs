using EFcrudMVC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EFcrudMVC.Controllers
{
    public class TrainerController : Controller
    {
        private readonly KDataContext _dbContext;

        public TrainerController(KDataContext dbContext)
        {
            _dbContext = dbContext;
        }
        public IActionResult Index()
        {
            var trainers = _dbContext.Trainers.Include("Subjects").ToList();
            return View(trainers);
        }

        public IActionResult Create()
        {
            ViewBag.Subjects = _dbContext.Subjects.ToList();

            return View(new Trainer { Subjects = new List<Subject>() });   
        }

        public IActionResult AfterCreate(Trainer trainer, int[] selectedSubjectsId)
        {
            var selectedSubjects = _dbContext.Subjects.Where(s => selectedSubjectsId.Contains(s.SubjectId)).ToList();

            trainer.Subjects = selectedSubjects;

            _dbContext.Trainers.Add(trainer);
            _dbContext.SaveChanges();

            return Redirect("/Trainer/Index");
        }

        public IActionResult Edit(int? id)
        {
            var trainer = _dbContext.Trainers.Include("Subjects").FirstOrDefault(t => t.TrainerId == id);

            if( trainer == null)
            {
                return NotFound();
            }

            ViewBag.Subjects = _dbContext.Subjects.ToList();

            return View(trainer);
        }

        [HttpPost]
        public IActionResult AfterEdit(Trainer trainer, int[] selectedSubjectIds)
        {
            var trainerToBeUpdarted = _dbContext.Trainers.Include("Subjects").FirstOrDefault(t => t.TrainerId == trainer.TrainerId);

            if (trainerToBeUpdarted == null)
                return NotFound();

            trainerToBeUpdarted.TrainerName = trainer.TrainerName;

            var selectedSubjects = _dbContext.Subjects.Where(s => selectedSubjectIds.Contains(s.SubjectId)).ToList();

            trainerToBeUpdarted.Subjects.Clear();

            foreach(var subject in selectedSubjects)
            {
                trainerToBeUpdarted.Subjects.Add(subject);
            }

            _dbContext.SaveChanges();

            return Redirect("/Trainer/Index");

        }

        public IActionResult Delete(int? id)
        {
            var trainer = _dbContext.Trainers.Find(id);

            if (trainer == null)
            {
                return NotFound();
            }

            _dbContext.Trainers.Remove(trainer);
            _dbContext.SaveChanges();

            return Redirect("/Trainer/Index");
        }


    }
}
