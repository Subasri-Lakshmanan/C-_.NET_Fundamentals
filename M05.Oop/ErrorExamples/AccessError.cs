// This file shows a compile error from the slides.
// It is excluded from the build (see the .csproj file).

BankAccount acc = new BankAccount();
acc.balance = 1000000;

class BankAccount
{
    private decimal balance;
}
