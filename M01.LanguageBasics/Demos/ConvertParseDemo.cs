namespace M01.LanguageBasics.Demos;

public static class ConvertParseDemo
{
    public static void Run()
    {
        string ageText = "24";
        int age = int.Parse(ageText);
        int nextYear = Convert.ToInt32(ageText) + 1;

        Console.WriteLine($"Age next year: {nextYear}");

        string pinText = "12ab";
        if (int.TryParse(pinText, out int pin))
            Console.WriteLine($"PIN: {pin}");
        else
            Console.WriteLine("Invalid PIN. Please enter numbers only.");
    }
}
