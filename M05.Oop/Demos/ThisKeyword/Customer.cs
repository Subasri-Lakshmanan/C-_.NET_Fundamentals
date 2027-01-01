namespace M05.Oop.Demos.ThisKeyword;

class Customer
{
    private string name;
    private string email;

    public Customer(string name, string email)
    {
        this.name = name;
        this.email = email;
    }

    public void Show()
    {
        Console.WriteLine($"{this.name} <{this.email}>");
    }
}
