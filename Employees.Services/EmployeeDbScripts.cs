namespace Employees.Services;

static internal class EmployeeDbScripts
{
    public static readonly string GetEmployeesScript =
        "SELECT EmployeeID, FirstName, LastName, Email, DateOfBirth, Salary FROM dbo.Employees";

    public static readonly string GetNumberOfHighPaidEmployeesScript =
        @"SELECT COUNT(EmployeeID) FROM dbo.Employees
            GROUP BY Salary, EmployeeID
            HAVING Salary > (SELECT AVG(Salary) FROM dbo.Employees);";

    public static readonly string CreateEmployeeScript =
        @"INSERT INTO dbo.Employees (FirstName, LastName, Email, DateOfBirth, Salary)
            VALUES (@FirstName, @LastName, @Email, @DateOfBirth, @Salary)";

    public static readonly string DeleteEmployeeScript = "DELETE FROM dbo.Employees WHERE EmployeeID = @Id";

    public static string GetScriptForUpdate(string fieldName) =>
        $"UPDATE dbo.Employees SET {fieldName} = @Value WHERE EmployeeID = @Id";
}
