using Day1.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RepositoryPattern.DTOs;
using RepositoryPattern.Repositories.Abstraction;
using System.Runtime.InteropServices;
using System.Transactions;

namespace RepositoryPattern.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentController : ControllerBase
    {
        private readonly IDepartmentRepository departmentRepository;
        private readonly IGenericRepository<Department> genericRepository;

        public DepartmentController(IGenericRepository<Department> genericRepository, IDepartmentRepository departmentRepository)
        {
            this.genericRepository = genericRepository;
            this.departmentRepository = departmentRepository;
        }

        // Get /api/Department/
        [HttpGet]
        public IActionResult GetAll()
        {
            var depts = genericRepository.GetAll();
            return Ok(depts);
        }

        [HttpGet("{id:int}")]
        public IActionResult GetById(int id)
        {
            var dept = genericRepository.GetById(id);
            if(dept is null)
            {
                return NotFound();
            }
            return Ok(dept);
        }

        [HttpGet("{location:alpha}")]
        public IActionResult GetByLocation(string location)
        {
            var depts = departmentRepository.GetByLocation(location);
            if(depts is null)
            {
                return NotFound();
            }

            return Ok(depts);
        }

        // Post /api/Department/
        [HttpPost]
        public IActionResult AddDepartment(DepartmentDto departmentDto)
        {
            var dept = new Department()
            {
                Name = departmentDto.Name,
                Location = departmentDto.Locaation
            };

            genericRepository.Add(dept);
            genericRepository.Save();
            return CreatedAtAction("GetById", new { id = dept.Id });
        }

        // Put /api/Department/4
        [HttpPut("{id: int}")]
        public IActionResult UpdateDepartment(int id, Department department)
        {
            if(id != department.Id)
            {
                return BadRequest();
            }

            genericRepository.Update(id, department);
            genericRepository.Save();
            return NoContent();
        }
    }
}
