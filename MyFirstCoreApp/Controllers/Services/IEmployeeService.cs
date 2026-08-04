using MyFirstCoreApp.Models;

namespace MyFirstCoreApp.Services
{
    public interface IEmployeeService
    {
        List<Employee> GetEmployees();
        Employee? GetEmployeeById(int id);
        Employee AddEmployee(Employee employee);
    }
}