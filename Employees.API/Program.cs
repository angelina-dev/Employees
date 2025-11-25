// See https://aka.ms/new-console-template for more information
using Employees.UI.Services;
using System.Text;

bool isShowMenu = true;
IEmployeesMenuService menuService = new EmployeesMenuService();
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
    catch(Exception ex)
    {
        Console.WriteLine(ex.Message);
        Console.WriteLine();
    }
}

