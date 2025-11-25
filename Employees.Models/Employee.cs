namespace Employees.Models;

public class Employee
{
    public int? EmployeeId { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Email { get; set; }
    public DateTime DateOfBirth { get; set; }
    public decimal Salary { get; set; } 

    public override string ToString() =>
        $"EmployeeId: {EmployeeId}, FirstName: {FirstName}, LastName: {LastName}, Email: {Email}, " +
        $"DateOfBirth: {DateOfBirth.ToString("dd.MM.yyyy")}, Salary: {Salary}";
}
