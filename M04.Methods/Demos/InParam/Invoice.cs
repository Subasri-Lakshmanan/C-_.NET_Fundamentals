namespace M04.Methods.Demos.InParam;

class Invoice
{
    public static void Print(in decimal amount)
    {
        Console.WriteLine($"Invoice amount: Rs.{amount}");
    }
}
