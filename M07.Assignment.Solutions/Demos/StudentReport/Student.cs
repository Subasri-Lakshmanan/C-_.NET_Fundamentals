namespace M07.Assignment.Solutions.Demos.StudentReport;

class Student
{
    public string Name { get; set; }
    public int RollNo { get; set; }
    public int Maths { get; set; }
    public int Science { get; set; }
    public int English { get; set; }

    public Student(string name, int rollNo)
    {
        Name = name;
        RollNo = rollNo;
    }

    public Student(string name, int rollNo, int maths, int science, int english)
        : this(name, rollNo)
    {
        Maths = maths;
        Science = science;
        English = english;
    }

    public int GetTotal()
    {
        return Maths + Science + English;
    }

    public int GetTotal(int bonusMarks)
    {
        return GetTotal() + bonusMarks;
    }

    public void PrintReport()
    {
        Console.WriteLine($"{RollNo} | {Name} | Total: {GetTotal()}");
    }

    public void PrintReport(bool showGrade)
    {
        double avg = GetTotal() / 3.0;
        string grade = avg >= 75 ? "A" : avg >= 60 ? "B" : "C";
        Console.WriteLine($"{RollNo} | {Name} | Total: {GetTotal()} | Grade: {(showGrade ? grade : "-")}");
    }
}
