using Hcl.Payroll.Models;

namespace M05.Oop.Demos.Namespaces;

public static class NamespacesDemo
{
    public static void Run()
    {
        Employee emp = new Employee();
        emp.Name = "Divya";
        Console.WriteLine($"Employee: {emp.Name}");
        Console.WriteLine($"Type    : {typeof(Employee).FullName}");
    }
}
