using M07.Assignment.Solutions.Demos;
using M07.Assignment.Solutions.Demos.StudentReport;

const string Title = "Day 2 Assignment - Solutions";

var programs = new (string Name, Action Run)[]
{
    ("Assignment 1: Grade calculator", GradeCalculatorSolution.Run),
    ("Assignment 2: Number patterns", NumberPatternsSolution.Run),
    ("Assignment 3: Student report", StudentReportSolution.Run),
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
