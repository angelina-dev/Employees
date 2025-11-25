using Employees.Services;

namespace Employees.UI.Services.Commands;

internal class ViewAllEmployeesCommand(IEmployeeService employeeService) : EmployeeCommandBase(employeeService)
{
    public override async Task Execute()
    {
        var employees = await _employeeService.GetEmployees();
        if (employees == null || employees.Count == 0)
        {
            Console.WriteLine("Сотрудников нет");
            return;
        }

        foreach (var employee in employees)
        {
            Console.WriteLine(employee);
        }
    }
}
