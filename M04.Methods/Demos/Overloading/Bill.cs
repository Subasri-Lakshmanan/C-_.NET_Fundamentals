namespace M04.Methods.Demos.Overloading;

class Bill
{
    public static decimal Calculate(decimal amount)
    {
        return amount;
    }

    public static decimal Calculate(decimal amount, decimal discount)
    {
        return amount - discount;
    }

    public static decimal Calculate(decimal amount, decimal discount,
                                    decimal gstPercent)
    {
        decimal afterDiscount = amount - discount;
        return afterDiscount + afterDiscount * gstPercent / 100;
    }
}
