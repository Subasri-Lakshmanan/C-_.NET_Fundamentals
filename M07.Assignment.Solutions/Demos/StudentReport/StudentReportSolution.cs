namespace M07.Assignment.Solutions.Demos.StudentReport;

public static class StudentReportSolution
{
    public static void Run()
    {
        Student s1 = new Student("Priya", 201);
        s1.Maths = 92; s1.Science = 85; s1.English = 88;

        Student s2 = new Student("Karthik", 202, 65, 58, 71);

        s1.PrintReport();
        s2.PrintReport(true);
        Console.WriteLine($"Karthik total with 10 bonus: {s2.GetTotal(10)}");
    }
}
