namespace M05.Oop.Demos.Constructor;

public static class ConstructorDemo
{
    public static void Run()
    {
        Employee e1 = new Employee();
        Employee e2 = new Employee("Rahul", 48000);

        Console.WriteLine($"{e1.Name} - Rs.{e1.Salary}");
        Console.WriteLine($"{e2.Name} - Rs.{e2.Salary}");
    }
}
