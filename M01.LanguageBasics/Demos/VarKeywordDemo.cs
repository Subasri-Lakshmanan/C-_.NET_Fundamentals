namespace M01.LanguageBasics.Demos;

public static class VarKeywordDemo
{
    public static void Run()
    {
        var city = "Chennai";
        var orderCount = 25;
        var price = 499.99;

        Console.WriteLine($"{city} -> {city.GetType().Name}");
        Console.WriteLine($"{orderCount} -> {orderCount.GetType().Name}");
        Console.WriteLine($"{price} -> {price.GetType().Name}");
    }
}
