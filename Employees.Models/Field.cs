namespace Employees.Models;

public class Field(string name, object value)
{
    public string Name { get; set; } = name;
    public object Value { get; set; } = value;
}
