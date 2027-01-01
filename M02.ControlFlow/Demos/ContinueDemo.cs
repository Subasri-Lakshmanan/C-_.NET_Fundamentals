namespace M02.ControlFlow.Demos;

public static class ContinueDemo
{
    public static void Run()
    {
        string[] products = { "Pen", "Notebook", "Bag", "Bottle" };
        int[] stock = { 20, 0, 5, 0 };

        for (int i = 0; i < products.Length; i++)
        {
            if (stock[i] == 0)
                continue;

            Console.WriteLine($"{products[i]} - {stock[i]} in stock");
        }
    }
}
