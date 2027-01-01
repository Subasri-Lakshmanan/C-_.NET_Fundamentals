using M01.LanguageBasics.Demos;

const string Title = "01 - Language Basics";

var programs = new (string Name, Action Run)[]
{
    ("Variables", VariablesDemo.Run),
    ("The var keyword", VarKeywordDemo.Run),
    ("double vs decimal", MoneyTypesDemo.Run),
    ("Constants", ConstantsDemo.Run),
    ("Arithmetic operators", ArithmeticDemo.Run),
    ("Assignment and increment", AssignmentDemo.Run),
    ("Comparison and logical (loan check)", LoanCheckDemo.Run),
    ("Type casting", CastingDemo.Run),
    ("Convert, Parse and TryParse", ConvertParseDemo.Run),
    ("Value vs reference types", ValueVsReferenceDemo.Run),
    ("Quick Check 1", QuickCheck1Demo.Run),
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
