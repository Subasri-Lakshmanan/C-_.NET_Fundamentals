namespace M06.Lab2.Demos.StudentLab;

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

    public Student(string name, int rollNo,
                   int maths, int science, int english)
        : this(name, rollNo)
    {
        Maths = maths;
        Science = science;
        English = english;
    }

    public double GetAverage()
    {
        return (Maths + Science + English) / 3.0;
    }

    public double GetAverage(int practical)
    {
        return (Maths + Science + English + practical) / 4.0;
    }

    public void PrintReport()
    {
        Console.WriteLine($"{RollNo} {Name}: Avg {GetAverage():F2}");
    }
}
