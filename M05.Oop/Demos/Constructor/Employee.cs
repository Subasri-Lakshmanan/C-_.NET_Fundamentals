namespace M05.Oop.Demos.Constructor;

class Employee
{
    public string Name { get; set; }
    public decimal Salary { get; set; }

    public Employee()
    {
        Name = "New Joiner";
        Salary = 25000;
    }

    public Employee(string name, decimal salary)
    {
        Name = name;
        Salary = salary;
    }
}
