namespace M01.LanguageBasics.Demos;

public static class ArithmeticDemo
{
    public static void Run()
    {
        int totalItems = 17;
        int boxSize = 5;

        Console.WriteLine($"Full boxes  : {totalItems / boxSize}");
        Console.WriteLine($"Items left  : {totalItems % boxSize}");
        Console.WriteLine($"Exact boxes : {totalItems / 5.0}");
    }
}
