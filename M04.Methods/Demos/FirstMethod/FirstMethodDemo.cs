namespace M04.Methods.Demos.FirstMethod;

public static class FirstMethodDemo
{
    public static void Run()
    {
        double bill1 = Billing.AddGst(1000);
        double bill2 = Billing.AddGst(2500);

        Console.WriteLine($"Bill 1: {bill1}");
        Console.WriteLine($"Bill 2: {bill2}");
    }
}
