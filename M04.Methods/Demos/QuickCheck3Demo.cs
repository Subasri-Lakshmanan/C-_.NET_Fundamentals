namespace M04.Methods.Demos;

public static class QuickCheck3Demo
{
    public static void Run()
    {
        int x = 10;
        Change(x);
        ChangeRef(ref x);
        Console.WriteLine(x);
    }

    static void Change(int n) { n = 50; }

    static void ChangeRef(ref int n) { n = 99; }
}
