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
        $"id: {EmployeeId}, имя: {FirstName}, фамилия: {LastName}, e-mail: {Email}, " +
        $"дата рождения: {DateOfBirth.ToString("dd.MM.yyyy")}, зарплата: {Salary}";
}
