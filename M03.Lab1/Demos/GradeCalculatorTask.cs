namespace M03.Lab1.Demos;

public static class GradeCalculatorTask
{
    public static void Run()
    {
        Console.Write("Enter Maths marks: ");
        int maths = Convert.ToInt32(Console.ReadLine());
        Console.Write("Enter Science marks: ");
        int science = Convert.ToInt32(Console.ReadLine());
        Console.Write("Enter English marks: ");
        int english = Convert.ToInt32(Console.ReadLine());

        double average = (maths + science + english) / 3.0;

        string grade = average switch
        {
            >= 90 => "A+",
            >= 75 => "A",
            >= 60 => "B",
            >= 40 => "C",
            _     => "Fail"
        };

        Console.WriteLine($"Average: {average:F2}");
        Console.WriteLine($"Grade  : {grade}");
    }
}
