using Employees.Services;

namespace Employees.UI.Services.Commands;

internal class DisplayHighPaidEmployeesCountCommand(IEmployeeService employeeService) : EmployeeCommandBase(employeeService)
{
    public override async Task Execute()
    {
        var count = await _employeeService.GetHighPaidEmployeesCount();
        Console.WriteLine(count);
    }
}
