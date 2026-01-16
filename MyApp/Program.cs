
using Domain.Models;
using Infrastructure.Services;

EmployeeService employservices= new EmployeeService();
DepartmentService departmentService = new DepartmentService();
var employee1 = new Employee()
{
    FirstName = "Sukhrob",
    LastName = "Sarikhanov",
    BirthDate = "14.09.2008",
    Salary = 5000,
};
var department1= new Department()
{
    Name = "Sukhrob",
    Description = "none",
};
employservices.AddEmployees(employee1);
List<Employee> employees= employservices.GetEmployees();
foreach (var item in employees)
{
    Console.WriteLine($"FistName: {item.FirstName}, LastName: {item.LastName},");
}