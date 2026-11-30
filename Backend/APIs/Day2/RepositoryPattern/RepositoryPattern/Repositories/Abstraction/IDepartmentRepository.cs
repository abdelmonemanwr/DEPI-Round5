using Day1.Models;

namespace RepositoryPattern.Repositories.Abstraction
{
    public interface IDepartmentRepository
    {
        public List<Department>? GetByLocation(string location);
    }
}
