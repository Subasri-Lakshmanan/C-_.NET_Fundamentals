namespace M01.LanguageBasics.Demos;

public static class VariablesDemo
{
    public static void Run()
    {
        string employeeName = "Priya";
        int age = 23;
        double salary = 45000.50;
        char grade = 'A';
        bool isPermanent = true;

        Console.WriteLine($"Name: {employeeName}, Age: {age}");
        Console.WriteLine($"Salary: {salary}, Grade: {grade}");
        Console.WriteLine($"Permanent: {isPermanent}");
    }
}
