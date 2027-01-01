namespace M04.Methods.Demos.Overloading;

public static class OverloadingDemo
{
    public static void Run()
    {
        Console.WriteLine(Bill.Calculate(1000));
        Console.WriteLine(Bill.Calculate(1000, 100));
        Console.WriteLine(Bill.Calculate(1000, 100, 18));
    }
}
