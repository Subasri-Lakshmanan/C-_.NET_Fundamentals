namespace M04.Methods.Demos.FirstMethod;

class Billing
{
    public static double AddGst(double amount)
    {
        return amount + amount * 18 / 100;
    }
}
