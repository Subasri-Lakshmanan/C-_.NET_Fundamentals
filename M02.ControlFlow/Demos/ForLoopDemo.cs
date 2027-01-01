namespace M02.ControlFlow.Demos;

public static class ForLoopDemo
{
    public static void Run()
    {
        int monthlySaving = 2000;
        int totalSaved = 0;

        for (int month = 1; month <= 6; month++)
        {
            totalSaved += monthlySaving;
            Console.WriteLine($"Month {month}: Rs.{totalSaved}");
        }
    }
}
