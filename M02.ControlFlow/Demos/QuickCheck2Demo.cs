namespace M02.ControlFlow.Demos;

public static class QuickCheck2Demo
{
    public static void Run()
    {
        for (int i = 1; i <= 5; i++)
        {
            if (i == 3) continue;
            if (i == 5) break;
            Console.Write(i + " ");
        }
    }
}
