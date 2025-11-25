using Employees.Services;

namespace Employees.UI.Services.Commands;

abstract internal class CommandBase(IEmployeeService employeeService)
{
    protected readonly IEmployeeService _employeeService = employeeService;

    public abstract Task Execute();
}
