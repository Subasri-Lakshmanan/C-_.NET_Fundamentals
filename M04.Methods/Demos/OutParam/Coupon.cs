namespace M04.Methods.Demos.OutParam;

class Coupon
{
    public static bool TryGetDiscount(string code, out int discount)
    {
        if (code == "SAVE20") { discount = 20; return true; }
        if (code == "SAVE10") { discount = 10; return true; }
        discount = 0;
        return false;
    }
}
