namespace M02.ControlFlow.Demos;

public static class SwitchStatementDemo
{
    public static void Run()
    {
        string day = "Saturday";

        switch (day)
        {
            case "Monday":
                Console.WriteLine("Weekly team meeting at 10 AM");
                break;
            case "Friday":
                Console.WriteLine("Submit timesheet today");
                break;
            case "Saturday":
            case "Sunday":
                Console.WriteLine("Weekend: support team on call");
                break;
            default:
                Console.WriteLine("Normal working day");
                break;
        }
    }
}
