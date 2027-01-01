namespace M07.Assignment.Solutions.Demos;

public static class NumberPatternsSolution
{
    public static void Run()
    {
        int rows = 4;

        Console.WriteLine("Pattern A");
        for (int i = rows; i >= 1; i--)
        {
            for (int j = 1; j <= i; j++) Console.Write(j + " ");
            Console.WriteLine();
        }

        Console.WriteLine("Pattern B");
        for (int i = 1; i <= rows; i++)
        {
            for (int j = 1; j <= i; j++) Console.Write(i + " ");
            Console.WriteLine();
        }

        Console.WriteLine("Pattern C");
        for (int i = 1; i <= rows; i++)
        {
            for (int j = 1; j <= i; j++) Console.Write((i + j) % 2 == 0 ? "1 " : "0 ");
            Console.WriteLine();
        }
    }
}
