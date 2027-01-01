using M02.ControlFlow.Demos;

const string Title = "02 - Control Flow";

var programs = new (string Name, Action Run)[]
{
    ("if / else (delivery charge)", DeliveryChargeDemo.Run),
    ("else if ladder (customer tier)", CustomerTierDemo.Run),
    ("Nested if (ATM withdraw)", AtmWithdrawDemo.Run),
    ("switch statement", SwitchStatementDemo.Run),
    ("switch expression", SwitchExpressionDemo.Run),
    ("switch expression with ranges", GradeSwitchDemo.Run),
    ("while loop (OTP countdown)", WhileLoopDemo.Run),
    ("for loop (savings)", ForLoopDemo.Run),
    ("foreach loop (cart)", ForeachLoopDemo.Run),
    ("break (employee search)", BreakDemo.Run),
    ("continue (in-stock products)", ContinueDemo.Run),
    ("Quick Check 2", QuickCheck2Demo.Run),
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
