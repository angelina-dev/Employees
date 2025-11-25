using Employees.Models;

namespace Employees.Services;

public interface IEmployeeService
{
    Task<IList<Employee>> GetEmployees();
    Task<int> GetHighPaidEmployeesCount();
    Task CreateEmployee(Employee employee);
    Task UpdateEmployee(int id, Field field);
    Task DeleteEmployee(int id);
}
