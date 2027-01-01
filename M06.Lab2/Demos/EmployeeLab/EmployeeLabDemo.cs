namespace M06.Lab2.Demos.EmployeeLab;

public static class EmployeeLabDemo
{
    public static void Run()
    {
        Employee e1 = new Employee("Suresh", 40000);
        Employee e2 = new Employee("Lakshmi", 60000, "Team Lead");

        Console.WriteLine(e1.GetSalary());
        Console.WriteLine(e1.GetSalary(5000));
        Console.WriteLine(e2.GetSalary(5000, 10));
        e2.PrintCard();
    }
}
