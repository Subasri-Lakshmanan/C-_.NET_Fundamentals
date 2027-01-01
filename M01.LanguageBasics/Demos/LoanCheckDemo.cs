namespace M01.LanguageBasics.Demos;

public static class LoanCheckDemo
{
    public static void Run()
    {
        int age = 26;
        int monthlySalary = 32000;
        bool hasDefaulted = false;

        bool isEligible = age >= 21 && monthlySalary >= 25000 && !hasDefaulted;

        Console.WriteLine($"Age OK     : {age >= 21}");
        Console.WriteLine($"Salary OK  : {monthlySalary >= 25000}");
        Console.WriteLine($"Eligible   : {isEligible}");
    }
}
