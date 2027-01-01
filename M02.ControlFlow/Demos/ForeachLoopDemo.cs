namespace M02.ControlFlow.Demos;

public static class ForeachLoopDemo
{
    public static void Run()
    {
        string[] cartItems = { "Laptop", "Mouse", "Keyboard" };
        int[] prices = { 55000, 450, 1200 };

        foreach (string item in cartItems)
        {
            Console.WriteLine($"Item: {item}");
        }

        int total = 0;
        foreach (int price in prices)
        {
            total += price;
        }
        Console.WriteLine($"Cart total: Rs.{total}");
    }
}
