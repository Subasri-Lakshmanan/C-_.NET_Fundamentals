namespace M02.ControlFlow.Demos;

public static class DeliveryChargeDemo
{
    public static void Run()
    {
        double orderAmount = 650;
        double deliveryCharge;

        if (orderAmount >= 500)
        {
            deliveryCharge = 0;
            Console.WriteLine("Free delivery!");
        }
        else
        {
            deliveryCharge = 40;
            Console.WriteLine("Delivery charge: Rs.40");
        }
        Console.WriteLine($"Pay: Rs.{orderAmount + deliveryCharge}");
    }
}
