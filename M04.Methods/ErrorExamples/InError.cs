// This file shows a compile error from the slides.
// It is excluded from the build (see the .csproj file).

decimal invoiceAmount = 15750.50m;
Invoice.Print(in invoiceAmount);

class Invoice
{
    public static void Print(in decimal amount)
    {
        amount = 0;
    }
}
