using Employees.Models;
using Employees.UI.Exceptions;

namespace Employees.UI.Services;

internal class EmployeeInputService : IEmployeeInputService
{
    public Employee InputEmployee() => new ()
        {
            FirstName = EmployeeInputFieldService.InputFirstName(),
            LastName = EmployeeInputFieldService.InputLastName(),
            Email = EmployeeInputFieldService.InputEmail(),
            DateOfBirth = EmployeeInputFieldService.InputDateOfBirth(),
            Salary = EmployeeInputFieldService.InputSalary()
        };

    public Field InputEmployeeField()
    {
        Console.WriteLine("Какое поле вы хотите обновить: имя, фамилию, e-mail, дату рождения или зарплату?");
        var field = Console.ReadLine()?.ToLower();

        return field switch
        {
            "имя" => new Field("FirstName", EmployeeInputFieldService.InputFirstName()),
            "фамилию" => new Field("LastName", EmployeeInputFieldService.InputLastName()),
            "e-mail" => new Field("Email", EmployeeInputFieldService.InputEmail()),
            "дату рождения" => new Field("DateOfBirth", EmployeeInputFieldService.InputDateOfBirth()),
            "зарплату" => new Field("Salary", EmployeeInputFieldService.InputSalary()),
            _ => throw new NotSupportedException("Поле не поддерживается"),
        };
    }

    public int GetEmployeeId()
    {
        Console.WriteLine("Введите id сотрудника");
        var id = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(id))
        {
            throw new EmployeeValidationException("id сотрудника не должно быть пустое");
        }

        return Convert.ToInt32(id);
    }
}
