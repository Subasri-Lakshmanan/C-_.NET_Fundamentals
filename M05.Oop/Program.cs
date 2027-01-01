using M05.Oop.Demos.AccessModifiers;
using M05.Oop.Demos.ClassObject;
using M05.Oop.Demos.ComputedProperty;
using M05.Oop.Demos.Constructor;
using M05.Oop.Demos.Namespaces;
using M05.Oop.Demos.Properties;
using M05.Oop.Demos.QuickCheck4;
using M05.Oop.Demos.ThisKeyword;

const string Title = "05 - OOP Concepts";

var programs = new (string Name, Action Run)[]
{
    ("Class, fields and objects", ClassObjectDemo.Run),
    ("Properties with validation", PropertiesDemo.Run),
    ("Computed property", ComputedPropertyDemo.Run),
    ("Constructors", ConstructorDemo.Run),
    ("The this keyword", ThisKeywordDemo.Run),
    ("Access modifiers (bank account)", AccessModifiersDemo.Run),
    ("Namespaces", NamespacesDemo.Run),
    ("Quick Check 4", QuickCheck4Demo.Run),
};

// Run one program directly: dotnet run -- 3
if (args.Length > 0 && int.TryParse(args[0], out int direct) && direct >= 1 && direct <= programs.Length)
{
    programs[direct - 1].Run();
    return;
}

while (true)
{
    Console.WriteLine();
    Console.WriteLine($"===== {Title} =====");
    for (int i = 0; i < programs.Length; i++)
    {
        Console.WriteLine($"{i + 1,2}. {programs[i].Name}");
    }
    Console.WriteLine(" 0. Exit");
    Console.Write("Choose a program number: ");

    string? input = Console.ReadLine();
    if (input is null || input.Trim() == "0")
    {
        break;
    }

    if (int.TryParse(input, out int choice) && choice >= 1 && choice <= programs.Length)
    {
        Console.WriteLine();
        Console.WriteLine($"--- {programs[choice - 1].Name} ---");
        programs[choice - 1].Run();
    }
    else
    {
        Console.WriteLine("Invalid choice. Please try again.");
    }
}
