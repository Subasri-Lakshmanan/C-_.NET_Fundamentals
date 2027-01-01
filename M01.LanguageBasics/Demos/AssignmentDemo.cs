namespace M01.LanguageBasics.Demos;

public static class AssignmentDemo
{
    public static void Run()
    {
        int walletBalance = 1000;
        walletBalance += 500;
        walletBalance -= 200;

        int loginCount = 0;
        loginCount++;
        loginCount++;

        Console.WriteLine($"Wallet : {walletBalance}");
        Console.WriteLine($"Logins : {loginCount}");
    }
}
