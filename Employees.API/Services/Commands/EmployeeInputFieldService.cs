using Employees.UI.Exceptions;
using System.Globalization;
using System.Text.RegularExpressions;

namespace Employees.UI.Services.Commands;

internal static class EmployeeInputFieldService
{
    private const byte MaxFirstNameLength = 50;
    private const byte MaxLastNameLength = 50;
    private const byte MaxEmailLength = 100;
    private const byte MaxSalaryLength = 10;
    private static readonly Regex EmailRegex = new (@"^\S+@\S+$", RegexOptions.Compiled);

    public static string InputFirstName()
    {
        Console.WriteLine("Введите имя сотрудника");
        var firstName = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(firstName) || firstName.Length > MaxFirstNameLength)
        {
            throw new EmployeeValidationException($"Имя сотрудника должно быть не пустое, длина <= {MaxFirstNameLength} символов");
        }

        return firstName;
    }

    public static string InputLastName()
    {
        Console.WriteLine("Введите фамилию сотрудника");
        var lastName = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(lastName) || lastName.Length > MaxLastNameLength)
        {
            throw new EmployeeValidationException($"Фамилия сотрудника должна быть не пустая, длина <= {MaxLastNameLength} символов");
        }

        return lastName;
    }

    public static string InputEmail()
    {
        Console.WriteLine("Введите e-mail");
        var email = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(email) || email.Length > MaxEmailLength)
        {
            throw new EmployeeValidationException($"E-mail должен быть не пустой, длина <= {MaxEmailLength} символов");
        }

        if (!EmailRegex.IsMatch(email))
        {
            throw new EmployeeValidationException("E-mail имеет некорректный формат");
        }

        return email;
    }

    public static DateTime InputDateOfBirth()
    {
        Console.WriteLine("Введите дату рождения (ДД.ММ.ГГГГ)");
        var dateOfBirth = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(dateOfBirth))
        {
            throw new EmployeeValidationException("Дата рождения не должна быть пустая");
        }

        return DateTime.ParseExact(dateOfBirth, "dd.MM.yyyy", CultureInfo.InvariantCulture);
    }

    public static decimal InputSalary()
    {
        Console.WriteLine("Введите зарплату");
        var salary = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(salary) || salary.Length > MaxSalaryLength)
        {
            throw new EmployeeValidationException($"Зарплата должна быть не пустая, длина <= {MaxSalaryLength} символов");
        }

        return Convert.ToDecimal(salary);
    }

    public static int InputEmployeeId()
    {
        Console.WriteLine("Введите id сотрудника");
        var id = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(id))
        {
            throw new EmployeeValidationException("id сотрудника не должно быть пустое");
        }

        return Convert.ToInt32(id);
    }
}
