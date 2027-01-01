using M03.Lab1.Demos;

const string Title = "03 - Hands-on Lab 1";

var programs = new (string Name, Action Run)[]
{
    ("Task 1: Fuel bill", FuelBillTask.Run),
    ("Task 2: Grade calculator", GradeCalculatorTask.Run),
    ("Task 3a: Star triangle", StarPatternTask.Run),
    ("Task 3b: Number triangle", NumberPatternTask.Run),
    ("Task 3c: Floyd's triangle", FloydPatternTask.Run),
    ("Task 4: Pyramid", PyramidPatternTask.Run),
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
