using Employees.Models;
using Employees.Services;

namespace Employees.UI.Services.Commands;

internal class AddNewEmployeeCommand(IEmployeeService employeeService) : EmployeeCommandBase(employeeService)
{
    public override async Task Execute()
    {
        var employee = InputEmployee();
        await _employeeService.CreateEmployee(employee);
    }

    private static Employee InputEmployee() => new()
        {
            FirstName = EmployeeInputFieldService.InputFirstName(),
            LastName = EmployeeInputFieldService.InputLastName(),
            Email = EmployeeInputFieldService.InputEmail(),
            DateOfBirth = EmployeeInputFieldService.InputDateOfBirth(),
            Salary = EmployeeInputFieldService.InputSalary()
        };
}
