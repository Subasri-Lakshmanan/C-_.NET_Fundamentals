namespace M06.Lab2.Demos.EmployeeLab;

class Employee
{
    public string Name { get; set; }
    public decimal BasicPay { get; set; }
    public string Role { get; set; }

    public Employee(string name, decimal basicPay)
    {
        Name = name;
        BasicPay = basicPay;
        Role = "Developer";
    }

    public Employee(string name, decimal basicPay, string role)
        : this(name, basicPay)
    {
        Role = role;
    }

    public decimal GetSalary() => BasicPay;
    public decimal GetSalary(decimal bonus) => BasicPay + bonus;
    public decimal GetSalary(decimal bonus, int overtimeHours)
        => BasicPay + bonus + overtimeHours * 500;

    public void PrintCard()
    {
        Console.WriteLine($"{Name} | {Role} | Rs.{BasicPay}");
    }
}
