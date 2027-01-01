namespace M04.Methods.Demos.OutParam;

public static class OutParamDemo
{
    public static void Run()
    {
        if (Coupon.TryGetDiscount("SAVE20", out int percent))
            Console.WriteLine($"Coupon applied: {percent}% off");

        if (!Coupon.TryGetDiscount("FREE100", out int other))
            Console.WriteLine($"Invalid coupon (discount = {other})");
    }
}
