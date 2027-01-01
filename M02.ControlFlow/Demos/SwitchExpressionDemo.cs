namespace M02.ControlFlow.Demos;

public static class SwitchExpressionDemo
{
    public static void Run()
    {
        string orderStatus = "Shipped";

        string message = orderStatus switch
        {
            "Placed"    => "We received your order",
            "Shipped"   => "Your order is on the way",
            "Delivered" => "Delivered. Thank you!",
            _           => "Unknown status"
        };

        Console.WriteLine(message);
    }
}
