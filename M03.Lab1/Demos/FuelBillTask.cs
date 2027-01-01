namespace M03.Lab1.Demos;

public static class FuelBillTask
{
    public static void Run()
    {
        Console.Write("Litres filled: ");
        double litres = Convert.ToDouble(Console.ReadLine());

        decimal pricePerLitre = 102.63m;
        decimal amount = (decimal)litres * pricePerLitre;
        int roundedAmount = (int)Math.Round(amount);

        Console.WriteLine($"Exact amount : Rs.{amount}");
        Console.WriteLine($"Pay (rounded): Rs.{roundedAmount}");
    }
}
