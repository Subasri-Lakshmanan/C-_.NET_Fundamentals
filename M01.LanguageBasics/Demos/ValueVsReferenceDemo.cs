namespace M01.LanguageBasics.Demos;

public static class ValueVsReferenceDemo
{
    public static void Run()
    {
        int originalPrice = 500;
        int copiedPrice = originalPrice;
        copiedPrice = 400;
        Console.WriteLine($"originalPrice   = {originalPrice}");

        int[] originalCart = { 100, 200 };
        int[] copiedCart = originalCart;
        copiedCart[0] = 999;
        Console.WriteLine($"originalCart[0] = {originalCart[0]}");
    }
}
