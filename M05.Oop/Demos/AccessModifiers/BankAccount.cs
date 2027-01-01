namespace M05.Oop.Demos.AccessModifiers;

class BankAccount
{
    public string HolderName { get; }
    private decimal balance;

    public BankAccount(string holderName)
    {
        HolderName = holderName;
    }

    public void Deposit(decimal amount) { balance += amount; }
    public void Withdraw(decimal amount) { balance -= amount; }
    public decimal GetBalance() { return balance; }
}
