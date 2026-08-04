using MyFirstCoreApp.Models;
using MyFirstCoreApp.Services;
using Serilog;
using MyFirstCoreApp.Middleware;
var builder = WebApplication.CreateBuilder(args);
builder.Host.UseSerilog((context, configuration) =>
{
    configuration.ReadFrom.Configuration(context.Configuration);
});


builder.Services.AddControllers();
builder.Services.AddSingleton<IEmployeeService, EmployeeService>();
var app = builder.Build();
app.UseMiddleware<ExceptionMiddleware>();
app.MapControllers();
app.MapGet("/", () => "Hello World pooja!");
app.MapGet("/employee", () =>
{
    var employee = new List<Employee>
    {
    new Employee{
        Id = 1,
        Name = "Pooja",
        Department = "Development"
    },
     new Employee{
        Id = 2,
        Name = "Pooja Dange",
        Department = "Development1"
    },
     new Employee{
        Id = 3,
        Name = "Pooja Pakhare",
        Department = "Development2"
    },
     new Employee{
        Id = 4,
        Name = "Pooja Dange Pakhare",
        Department = "Development3"
    }

    };
  return employee;
});

    app.MapGet("/employees/{id}", (int id) =>
{
    var employees = new List<Employee>
    {
        new Employee
        {
            Id = 1,
            Name = "Pooja",
            Department = "Development"
        },
        new Employee
        {
            Id = 2,
            Name = "Amit",
            Department = "QA"
        },
        new Employee
        {
            Id = 3,
            Name = "Neha",
            Department = "HR"
        }
    };

    var employee = employees.FirstOrDefault(e => e.Id == id);

      if (employee == null)
    {
        return Results.NotFound("Employee not found");
    }

    return Results.Ok(employee);
});

  app.MapPost("/employees", (Employee employee) =>
{
    return Results.Created($"/employees/{employee.Id}", employee);
});
app.Run();
