using System;

namespace Domain.Models;

public class Employee
{
    public int Id {get;set;}
    public string FirstName {get;set;} = "";
    public string LastName {get;set;} = "";
    public string BirthDate {get;set;} = " ";
    public decimal Salary {get;set;}
    public Department Department {get;set;}
}
