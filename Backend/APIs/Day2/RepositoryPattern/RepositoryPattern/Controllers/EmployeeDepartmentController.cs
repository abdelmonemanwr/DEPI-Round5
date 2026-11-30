using Day1.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RepositoryPattern.Repositories.Abstraction;
using RepositoryPattern.UoW;

namespace RepositoryPattern.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeDepartmentController : ControllerBase
    {
        //private readonly IGenericRepository<Department> genericDeptRepository;
        //private readonly IGenericRepository<Employee> genericEmpRepository;

        //public EmployeeDepartmentController(IGenericRepository<Department> genericDeptRepository, IGenericRepository<Employee> genericEmpRepository)
        //{
        //    this.genericDeptRepository = genericDeptRepository;
        //    this.genericEmpRepository = genericEmpRepository;
        //}

        //[HttpPost]
        //public IActionResult SaveOperation(Employee emp)
        //{
        //    if (emp.Department is null) 
        //        return BadRequest("deparment can't be null");
        //    genericDeptRepository.Add(emp?.Department);
        //    genericDeptRepository.Save();
        //    genericEmpRepository.Add(emp);
        //    genericEmpRepository.Save();
        //}

        private readonly UnitOfWork unit;

        public EmployeeDepartmentController(UnitOfWork unit)
        {
            this.unit = unit;
        }

        [HttpPost]
        public IActionResult SaveOperation(Employee emp)
        {
            if (emp.Department is null)
                return BadRequest("deparment can't be null");

            unit.DepartmentRepository.Add(emp.Department);
            //unit.DepartmentRepository.Save();

            unit.EmployeeRepository.Add(emp);
            //unit.EmployeeRepository.Save();

            unit.Complete();

            return Ok("saved");

        }
    }
}
