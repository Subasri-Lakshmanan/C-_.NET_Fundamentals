namespace M02.ControlFlow.Demos;

public static class GradeSwitchDemo
{
    public static void Run()
    {
        int marks = 82;

        string grade = marks switch
        {
            >= 90 => "A",
            >= 75 => "B",
            >= 50 => "C",
            _     => "F"
        };

        Console.WriteLine($"Marks: {marks}, Grade: {grade}");
    }
}
