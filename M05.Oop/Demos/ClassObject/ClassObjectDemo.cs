namespace M05.Oop.Demos.ClassObject;

public static class ClassObjectDemo
{
    public static void Run()
    {
        Product laptop = new Product();
        laptop.Name = "Laptop";
        laptop.Price = 55000;

        Product mouse = new Product();
        mouse.Name = "Mouse";
        mouse.Price = 450;

        Console.WriteLine($"{laptop.Name} costs Rs.{laptop.Price}");
        Console.WriteLine($"{mouse.Name} costs Rs.{mouse.Price}");
    }
}
