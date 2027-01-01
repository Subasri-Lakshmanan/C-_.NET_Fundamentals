namespace M02.ControlFlow.Demos;

public static class BreakDemo
{
    public static void Run()
    {
        int[] employeeIds = { 101, 105, 110, 115, 120 };
        int searchId = 110;

        foreach (int id in employeeIds)
        {
            Console.WriteLine($"Checking {id}...");
            if (id == searchId)
            {
                Console.WriteLine($"Found employee {id}");
                break;
            }
        }
    }
}
