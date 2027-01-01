using M04.Methods.Demos;
using M04.Methods.Demos.FirstMethod;
using M04.Methods.Demos.InParam;
using M04.Methods.Demos.OutParam;
using M04.Methods.Demos.Overloading;
using M04.Methods.Demos.RefParam;
using M04.Methods.Demos.VoidVsReturn;

const string Title = "04 - Methods & Functions";

var programs = new (string Name, Action Run)[]
{
    ("Your first method (AddGst)", FirstMethodDemo.Run),
    ("Return type vs void", VoidVsReturnDemo.Run),
    ("ref parameter (bonus)", RefParamDemo.Run),
    ("out parameter (coupon)", OutParamDemo.Run),
    ("in parameter (invoice)", InParamDemo.Run),
    ("Method overloading (bill)", OverloadingDemo.Run),
    ("Quick Check 3", QuickCheck3Demo.Run),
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
