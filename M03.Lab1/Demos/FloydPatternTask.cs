namespace M03.Lab1.Demos;

public static class FloydPatternTask
{
    public static void Run()
    {
        int rows = 4;
        int number = 1;

        for (int i = 1; i <= rows; i++)
        {
            for (int j = 1; j <= i; j++)
            {
                Console.Write(number + " ");
                number++;
            }
            Console.WriteLine();
        }
    }
}
