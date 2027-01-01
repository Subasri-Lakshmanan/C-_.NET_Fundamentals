namespace M04.Methods.Demos.VoidVsReturn;

public static class VoidVsReturnDemo
{
    public static void Run()
    {
        int total = Shop.CalculateTotal(3, 250);
        Shop.PrintReceipt("Arun", total);
    }
}
