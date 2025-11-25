namespace Employees.UI.Services;

using Employees.Models;

internal interface IEmployeeInputService
{
    Employee InputEmployee();
    Field InputEmployeeField();
    int GetEmployeeId();
}
