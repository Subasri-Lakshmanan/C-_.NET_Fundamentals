namespace M05.Oop.Demos.AccessModifiers;

public static class AccessModifiersDemo
{
    public static void Run()
    {
        BankAccount acc = new BankAccount("Ravi");
        acc.Deposit(5000);
        acc.Withdraw(1500);
        Console.WriteLine($"{acc.HolderName}'s balance: {acc.GetBalance()}");
    }
}
