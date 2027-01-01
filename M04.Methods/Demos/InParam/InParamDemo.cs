namespace M04.Methods.Demos.InParam;

public static class InParamDemo
{
    public static void Run()
    {
        decimal invoiceAmount = 15750.50m;
        Invoice.Print(in invoiceAmount);
    }
}
