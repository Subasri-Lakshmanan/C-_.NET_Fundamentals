namespace M02.ControlFlow.Demos;

public static class WhileLoopDemo
{
    public static void Run()
    {
        int secondsLeft = 5;

        while (secondsLeft > 0)
        {
            Console.WriteLine($"OTP valid for {secondsLeft} sec");
            secondsLeft--;
        }
        Console.WriteLine("OTP expired. Request a new one.");
    }
}
