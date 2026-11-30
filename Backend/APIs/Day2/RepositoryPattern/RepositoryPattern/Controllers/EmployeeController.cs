using Day1.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using RepositoryPattern.Repositories.Abstraction;
using System.ComponentModel.Design;

namespace Day1.Controllers
{
    //[Route("api/[Controller]/[Action]")]
    [Route("api/[Controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        //private readonly IEmployeeRepository employeeRepository;
        //public EmployeeController(IEmployeeRepository employeeRepository)
        //{
        //    this.employeeRepository = employeeRepository;
        //}

        private readonly IEmployeeRepository employeeRepository;
        private readonly GenericRepository<Employee> genericRepository;
        public EmployeeController(GenericRepository<Employee> genericRepository, IEmployeeRepository employeeRepository)
        {
            this.genericRepository = genericRepository;
            this.employeeRepository = employeeRepository;
        }

        [HttpGet]
        public ActionResult<List<Employee>> GetEmployees()
        {
            var emps = genericRepository.GetAll();
            return Ok(emps);
        }

        [HttpGet("{id:int}")]
        public ActionResult<Employee> GetEmployeeById(int id)
        {
            var emp = genericRepository.GetById(id);
            if(emp is null)
            {
                return NotFound();
            }
            return Ok(emp);
        }

        [HttpGet("{name:alpha}")]
        public ActionResult<Employee> GetEmployeeByName(string name)
        {
            var emp = employeeRepository.GetByName(name);
            if (emp is null)
            {
                return NotFound();
            }
            return Ok(emp);
        }

        [HttpPost]
        public ActionResult AddNewEmployee(Employee emp)
        {
            if(emp is null)
            {
                return BadRequest();
            }

            if(ModelState.IsValid==false)
            {
                return BadRequest(ModelState);
            }


            genericRepository.Add(emp);
            genericRepository.Save();
            //return Created("test", new {emp.Id});
            return CreatedAtAction($"GetEmployeeById/{emp.Id}", new {});
        }

        // api/employee/2
        [HttpPut("{id:int}")]
        public ActionResult EditNewEmployee(
            int id,
            [FromHeader] string test, 
            [FromBody]Employee emp)
        {
            if(emp is null)
            {
                return BadRequest();
            }

            if(ModelState.IsValid==false)
            {
                return BadRequest(ModelState);
            }

            if(id != emp.Id)
            {
                return BadRequest();
            }

            genericRepository.Update(id, emp);
            genericRepository.Save();
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public ActionResult DeleteEmployee(int id)
        {
            genericRepository.Delete(id);
            genericRepository.Save();
            return Ok();
        }


    }
}
