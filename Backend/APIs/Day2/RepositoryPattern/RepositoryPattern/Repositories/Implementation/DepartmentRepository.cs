using Day1.Models;
using RepositoryPattern.Repositories.Abstraction;

namespace RepositoryPattern.Repositories.Implementation
{
    public class DepartmentRepository : IDepartmentRepository
    {
        private readonly DepiContext db;

        public DepartmentRepository(DepiContext db)
        {
            this.db = db;
        }

        public List<Department>? GetByLocation(string location)
        {
            return db.Departments.Where(d => d.Location == location).ToList();
        }
    }
}
