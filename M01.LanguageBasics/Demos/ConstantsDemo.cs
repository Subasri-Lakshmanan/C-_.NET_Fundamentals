namespace M01.LanguageBasics.Demos;

public static class ConstantsDemo
{
    public static void Run()
    {
        const double GstRate = 18;
        const string CompanyName = "HCLTech";

        double billAmount = 2000;
        double gst = billAmount * GstRate / 100;

        Console.WriteLine($"{CompanyName} invoice");
        Console.WriteLine($"GST ({GstRate}%) : {gst}");
    }
}
