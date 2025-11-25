// See https://aka.ms/new-console-template for more information
using Employees.Services;
using Employees.UI.Services;
using System.Text;

bool isShowMenu = true;

IEmployeeService employeeService = new EmployeeService();
IEmployeesMenuService menuService = new EmployeesMenuService(employeeService);
Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

while (isShowMenu)
{
    try
    {
        isShowMenu = await menuService.ShowMenu();
    }
    catch(Exception ex) when (ex is FormatException or OverflowException)
    {
        Console.WriteLine("Ошибка в конвертации типа");
        Console.WriteLine();
    }
    catch(ArgumentOutOfRangeException)
    {
        Console.WriteLine("Значение за пределом возможных");
        Console.WriteLine();
    }
    catch(Exception ex)
    {
        Console.WriteLine(ex.Message);
        Console.WriteLine();
    }
}

