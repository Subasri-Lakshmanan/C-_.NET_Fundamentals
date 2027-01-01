namespace M05.Oop.Demos.Properties;

public static class PropertiesDemo
{
    public static void Run()
    {
        Employee emp = new Employee();
        emp.Name = "Kavya";
        emp.Salary = 52000;
        emp.Salary = -100;

        Console.WriteLine($"{emp.Name} earns Rs.{emp.Salary}");
    }
}
