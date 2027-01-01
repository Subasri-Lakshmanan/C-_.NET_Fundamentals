namespace M01.LanguageBasics.Demos;

public static class CastingDemo
{
    public static void Run()
    {
        int quantity = 3;
        double unitPrice = 99.99;

        double total = quantity * unitPrice;
        int roundedDown = (int)total;

        Console.WriteLine($"Total (double) : {total}");
        Console.WriteLine($"After (int)    : {roundedDown}");
        Console.WriteLine($"Math.Round     : {Math.Round(total)}");
    }
}
