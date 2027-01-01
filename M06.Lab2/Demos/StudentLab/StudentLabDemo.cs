namespace M06.Lab2.Demos.StudentLab;

public static class StudentLabDemo
{
    public static void Run()
    {
        Student s1 = new Student("Anitha", 101);
        s1.Maths = 88; s1.Science = 91; s1.English = 79;

        Student s2 = new Student("Vikram", 102, 78, 85, 92);

        s1.PrintReport();
        s2.PrintReport();
        Console.WriteLine($"With practical: {s2.GetAverage(95):F2}");
    }
}
