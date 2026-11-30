using Day1.Models;
using Microsoft.EntityFrameworkCore;
using RepositoryPattern.Repositories.Abstraction;

namespace RepositoryPattern.Repositories.Implementation
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly DepiContext db;

        public EmployeeRepository(DepiContext db)
        {
            this.db = db;
        }

        public Employee? GetByName(string name)
        {
            return db.Employees.AsNoTracking().Include(e=>e.Department).FirstOrDefault(e => e.Name == name);
        }

    }
}
