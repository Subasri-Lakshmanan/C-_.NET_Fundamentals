namespace M04.Methods.Demos.VoidVsReturn;

class Shop
{
    public static int CalculateTotal(int quantity, int price)
    {
        return quantity * price;
    }

    public static void PrintReceipt(string customer, int amount)
    {
        Console.WriteLine($"Customer : {customer}");
        Console.WriteLine($"Amount   : Rs.{amount}");
    }
}
