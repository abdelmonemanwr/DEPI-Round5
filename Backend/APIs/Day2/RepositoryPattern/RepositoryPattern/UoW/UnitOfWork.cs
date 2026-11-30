using Day1.Models;
using RepositoryPattern.Repositories.Abstraction;
using RepositoryPattern.Repositories.Implementation;

namespace RepositoryPattern.UoW
{
    public class UnitOfWork
    {
        //private int salary;
        //public int Salary
        //{
        //    get
        //    {
        //        return salary;
        //    }
        //    set
        //    {
        //        salary = value;
        //    }
        //}

        private readonly DepiContext db;
        private GenericRepository<Employee> employeeRepository;
        private GenericRepository<Department> departmentRepository;
        public UnitOfWork(DepiContext db)
        {
            this.db = db;
        }
        public GenericRepository<Employee> EmployeeRepository 
        { 
            get
            {
                return employeeRepository;
            }
            set
            {
                employeeRepository = new GenericRepository<Employee>(db);
            }
        }
        public GenericRepository<Department> DepartmentRepository
        {
            get
            {
                return departmentRepository;
            }

            set
            {
                departmentRepository = new GenericRepository<Department>(db);
            }
        }

        public int Complete()
        {
            return db.SaveChanges();
        }
    }
}
