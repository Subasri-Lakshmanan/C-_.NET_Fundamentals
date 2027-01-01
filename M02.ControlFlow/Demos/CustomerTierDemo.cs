namespace M02.ControlFlow.Demos;

public static class CustomerTierDemo
{
    public static void Run()
    {
        int rewardPoints = 7200;

        if (rewardPoints >= 10000)
            Console.WriteLine("Tier: Platinum");
        else if (rewardPoints >= 5000)
            Console.WriteLine("Tier: Gold");
        else if (rewardPoints >= 1000)
            Console.WriteLine("Tier: Silver");
        else
            Console.WriteLine("Tier: Basic");
    }
}
