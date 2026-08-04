using Microsoft.AspNetCore.Mvc;
using MyFirstCoreApp.Services;
using MyFirstCoreApp.Models;
namespace MyFirstCoreApp.Controllers
{
    
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeesController : ControllerBase
    {
        private readonly IEmployeeService _employeeService;
        private readonly ILogger<EmployeesController> _logger;
        private readonly IConfiguration _configuration;

        public EmployeesController(IEmployeeService employeeService,ILogger<EmployeesController> logger
        ,IConfiguration configuration)
{
    _employeeService = employeeService;
    _logger = logger;
    _configuration = configuration;
}

        [HttpGet]
        public IActionResult GetEmployees()
        {
            var employees = _employeeService.GetEmployees();

            return Ok(employees);
        }

        [HttpGet("{id}")]
public IActionResult GetEmployeeById(int id)
{
    _logger.LogInformation("Fetching employee with Id: {EmployeeId}", id);

    var employee = _employeeService.GetEmployeeById(id);

    if (employee == null)
    {
        _logger.LogWarning("Employee not found with Id: {EmployeeId}", id);

        return NotFound("Employee not found");
    }

    _logger.LogInformation("Employee found with Id: {EmployeeId}", id);

    return Ok(employee);
}
        [HttpPost]
public IActionResult AddEmployee(Employee employee)
{
    var createdEmployee = _employeeService.AddEmployee(employee);

    return CreatedAtAction(
        nameof(GetEmployeeById),
        new { id = createdEmployee.Id },
        createdEmployee);
}
[HttpGet("test-error")]
public IActionResult TestError()
{
    throw new Exception("Test exception from EmployeesController");
}
[HttpGet("configuration")]
public IActionResult GetConfiguration()
{
    var applicationName =
        _configuration["AppSettings:ApplicationName"];

    var companyName =
        _configuration["AppSettings:CompanyName"];

    var maxEmployeeCount =
        _configuration.GetValue<int>("AppSettings:MaxEmployeeCount");

    return Ok(new
    {
        applicationName,
        companyName,
        maxEmployeeCount
    });
}

    }
}