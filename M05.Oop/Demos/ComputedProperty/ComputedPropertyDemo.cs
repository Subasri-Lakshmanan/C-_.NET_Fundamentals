namespace M05.Oop.Demos.ComputedProperty;

public static class ComputedPropertyDemo
{
    public static void Run()
    {
        CartItem item = new CartItem();
        item.ProductName = "Headphones";
        item.Price = 1500;
        item.Quantity = 3;

        Console.WriteLine($"{item.ProductName} x {item.Quantity}");
        Console.WriteLine($"Total: Rs.{item.TotalPrice}");
    }
}
