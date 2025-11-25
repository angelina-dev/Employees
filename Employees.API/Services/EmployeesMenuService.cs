using Employees.Services;
using Employees.UI.Services.Commands;

namespace Employees.UI.Services;

internal class EmployeesMenuService(IEmployeeService employeeService) : IEmployeesMenuService
{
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
        EmployeeCommandBase command = null;
        switch (enteredText)
        {
            case "1": command = new AddNewEmployeeCommand(employeeService); break;
            case "2": command = new ViewAllEmployeesCommand(employeeService); break;
            case "3": command = new UpdateEmployeeCommand(employeeService); break;
            case "4": command = new DeleteEmployeeCommand(employeeService); break;
            case "5": command = new DisplayHighPaidEmployeesCountCommand(employeeService); break;
            case "6": return false;
            default: Console.WriteLine("Неожиданный текст!"); break;
        }

        await command?.Execute();
        Console.WriteLine();

        return true;
    }
}
