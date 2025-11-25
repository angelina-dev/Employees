using Employees.Models;
using Employees.Services;

namespace Employees.UI.Services.Commands;

internal class UpdateEmployeeCommand(IEmployeeService employeeService) : EmployeeCommandBase(employeeService)
{
    public override async Task Execute()
    {
        var id = EmployeeInputFieldService.InputEmployeeId();
        var field = InputEmployeeField();
        await _employeeService.UpdateEmployee(id, field);
    }

    private static Field InputEmployeeField()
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
}
