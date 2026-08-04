using MyFirstCoreApp.Models;

namespace MyFirstCoreApp.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly List<Employee> _employees = new()
        {
            new Employee
            {
                Id = 1,
                Name = "Pooja2",
                Department = "Development"
            },
            new Employee
            {
                Id = 2,
                Name = "Amit2",
                Department = "QA"
            },
            new Employee
            {
                Id = 3,
                Name = "Neha2",
                Department = "HR"
            }
        };

        public List<Employee> GetEmployees()
        {
            return _employees;
        }

        public Employee? GetEmployeeById(int id)
        {
            return _employees.FirstOrDefault(e => e.Id == id);
        }

        public Employee AddEmployee(Employee employee)
{
    _employees.Add(employee);

    return employee;
}
    }
}