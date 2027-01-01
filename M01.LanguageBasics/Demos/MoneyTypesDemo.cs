namespace M01.LanguageBasics.Demos;

public static class MoneyTypesDemo
{
    public static void Run()
    {
        double doubleTotal = 0.1 + 0.2;
        decimal decimalTotal = 0.1m + 0.2m;

        Console.WriteLine($"double  : {doubleTotal}");
        Console.WriteLine($"decimal : {decimalTotal}");
        Console.WriteLine($"int max : {int.MaxValue}");
    }
}
