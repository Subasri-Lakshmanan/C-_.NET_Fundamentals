namespace M05.Oop.Demos.Properties;

class Employee
{
    private decimal salary;

    public string Name { get; set; } = "";

    public decimal Salary
    {
        get { return salary; }
        set
        {
            if (value >= 0)
                salary = value;
            else
                Console.WriteLine("Salary cannot be negative!");
        }
    }
}
