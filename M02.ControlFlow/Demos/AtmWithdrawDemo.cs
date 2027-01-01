namespace M02.ControlFlow.Demos;

public static class AtmWithdrawDemo
{
    public static void Run()
    {
        bool isPinCorrect = true;
        int balance = 8000;
        int amount = 10000;

        if (isPinCorrect)
        {
            if (amount <= balance)
                Console.WriteLine("Please collect your cash.");
            else
                Console.WriteLine("Insufficient balance.");
        }
        else
        {
            Console.WriteLine("Wrong PIN.");
        }
    }
}
