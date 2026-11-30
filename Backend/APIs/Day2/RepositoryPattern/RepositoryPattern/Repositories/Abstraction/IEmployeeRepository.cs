using Day1.Models;

namespace RepositoryPattern.Repositories.Abstraction
{
    public interface IEmployeeRepository // : IGenericRepository<Employee>
    {
        public Employee? GetByName(string name);
    }
}
