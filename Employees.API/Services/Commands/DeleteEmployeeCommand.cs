using Employees.Services;

namespace Employees.UI.Services.Commands;

internal class DeleteEmployeeCommand(IEmployeeService employeeService) : EmployeeCommandBase(employeeService)
{
    public override async Task Execute()
    {
        var id = EmployeeInputFieldService.InputEmployeeId();
        await _employeeService.DeleteEmployee(id);
    }
}
