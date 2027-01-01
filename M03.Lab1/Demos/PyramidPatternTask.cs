namespace M03.Lab1.Demos;

public static class PyramidPatternTask
{
    public static void Run()
    {
        int rows = 4;

        for (int i = 1; i <= rows; i++)
        {
            Console.Write(new string(' ', rows - i));
            Console.WriteLine(new string('*', 2 * i - 1));
        }
    }
}
