using Employees.Services;

namespace Employees.UI.Services;

internal class EmployeesMenuService : IEmployeesMenuService
{
    private readonly IEmployeeInputService _inputService = new EmployeeInputService();
    private readonly IEmployeeService _employeeService = new EmployeeService();

    public async Task<bool> ShowMenu()
    {
        Console.WriteLine("Пожалуйста, выберите пункт меню (1 - 6):");
        Console.WriteLine("1 - Добавить нового сотрудника.");
        Console.WriteLine("2 - Посмотреть всех сотрудников.");
        Console.WriteLine("3 - Обновить информацию о сотруднике.");
        Console.WriteLine("4 - Удалить сотрудника.");
        Console.WriteLine("5 - Вывести кол-во сотрудников, зарплата (Salary) которых выше средней арифметической зарплаты по всем сотрудникам.");
        Console.WriteLine("6 - Выйти из приложения.");

        var enteredText = Console.ReadLine();
        switch (enteredText)
        {
            case "1": await AddNewEmployee(); break;
            case "2": await ViewAllEmployees(); break;
            case "3": await UpdateEmployee(); break;
            case "4": await DeleteEmployee(); break;
            case "5": await DisplayHighPaidEmployeesCount(); break;
            case "6": return false;
            default: Console.WriteLine("Неожиданный текст!"); break;
        }

        Console.WriteLine();

        return true;
    }

    private async Task AddNewEmployee()
    {
        var employee = _inputService.InputEmployee();
        await _employeeService.CreateEmployee(employee);
    }

    private async Task ViewAllEmployees()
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

    private async Task UpdateEmployee()
    {
        var id = _inputService.GetEmployeeId();
        var field = _inputService.InputEmployeeField();
        await _employeeService.UpdateEmployee(id, field);
    }

    private async Task DeleteEmployee()
    {
        var id = _inputService.GetEmployeeId();
        await _employeeService.DeleteEmployee(id);
    }

    private async Task DisplayHighPaidEmployeesCount()
    {
        var count = await _employeeService.GetHighPaidEmployeesCount();
        Console.WriteLine(count);
    }
}
