namespace M07.Assignment.Solutions.Demos;

public static class GradeCalculatorSolution
{
    public static void Run()
    {
        string[] subjects = { "Tamil", "English", "Maths", "Science", "Social" };
        int total = 0;
        bool failed = false;

        foreach (string sub in subjects)
        {
            Console.Write($"{sub} marks: ");
            int mark = Convert.ToInt32(Console.ReadLine());
            total += mark;
            if (mark < 35) failed = true;
        }

        double percentage = total / 5.0;
        string grade = failed ? "Fail" : percentage switch
        {
            >= 90 => "A+",
            >= 75 => "A",
            >= 60 => "B",
            >= 40 => "C",
            _     => "Fail"
        };

        Console.WriteLine($"Total      : {total}");
        Console.WriteLine($"Percentage : {percentage:F2}");
        Console.WriteLine($"Grade      : {grade}");
    }
}
