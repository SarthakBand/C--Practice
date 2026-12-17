using CRUDbackend.Models;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;

namespace CRUDbackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [EnableCors(PolicyName = "EmpPolicy")]

    public class EmpsController : Controller
    {
        private KDBContext _dbContext;

        public EmpsController(KDBContext dbContext)
        {
            _dbContext = dbContext;
        }

        //GET : api/emps
        [HttpGet]
        public IEnumerable<Emp> Get()
        {
            return _dbContext.Emps.ToList();
        }

        //GET : api/emps/1
        [HttpGet("{id}")]
        public Emp Get(int id)
        {
            return _dbContext.Emps.Find(id);
        }

        // POST : api/emps
        [HttpPost]
        public void Post([FromBody] Emp emp)
        {
            _dbContext.Emps.Add(emp);
            _dbContext.SaveChanges();
        }


        // PUT : api/emps/1
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] Emp empUpdated)
        {
            var empToBeUpdated = _dbContext.Emps.Find(id);
            empToBeUpdated.Name = empUpdated.Name;
            empToBeUpdated.Address = empUpdated.Address;

            _dbContext.SaveChanges();
        }

        // DELETE : api/emps/1
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
            var empToBeDeleted = _dbContext.Emps.Find(id);
            _dbContext.Emps.Remove(empToBeDeleted);
            _dbContext.SaveChanges();
        }
    }
}
