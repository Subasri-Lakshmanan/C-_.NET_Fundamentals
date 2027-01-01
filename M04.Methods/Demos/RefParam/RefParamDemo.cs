namespace M04.Methods.Demos.RefParam;

public static class RefParamDemo
{
    public static void Run()
    {
        int salary = 40000;
        Console.WriteLine($"Before bonus: {salary}");

        Payroll.AddBonus(ref salary, 5000);
        Console.WriteLine($"After bonus : {salary}");
    }
}
