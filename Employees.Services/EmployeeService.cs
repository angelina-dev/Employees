using Microsoft.Data.SqlClient;
using Dapper;
using Employees.Models;

namespace Employees.Services;

public class EmployeeService : IEmployeeService
{
    private static readonly string ConnectionString = "Server=localhost;Database=EmployeeDB;Integrated Security=True;Trusted_Connection=True;TrustServerCertificate=True;";
    
    public async Task<IList<Employee>> GetEmployees()
    {
        using var connection = new SqlConnection(ConnectionString);
        var employees = await connection.QueryAsync<Employee>(EmployeeDbScripts.GetEmployeesScript);

        return employees?.ToList();
    }

    public async Task<int> GetHighPaidEmployeesCount()
    {
        using var connection = new SqlConnection(ConnectionString);
        return await connection.ExecuteScalarAsync<int>(EmployeeDbScripts.GetNumberOfHighPaidEmployeesScript);
    }

    public async Task CreateEmployee(Employee employee)
    {
        using var connection = new SqlConnection(ConnectionString);
        await connection.ExecuteAsync(EmployeeDbScripts.CreateEmployeeScript, employee);
    }

    public async Task UpdateEmployee(int id, Field field)
    {
        using var connection = new SqlConnection(ConnectionString);
        await connection.ExecuteAsync(
            EmployeeDbScripts.GetScriptForUpdate(field.Name),
            new { field.Value, Id = id });
    }

    public async Task DeleteEmployee(int id)
    {
        using var connection = new SqlConnection(ConnectionString);
        await connection.ExecuteAsync(EmployeeDbScripts.DeleteEmployeeScript, new { Id = id });
    }
}
