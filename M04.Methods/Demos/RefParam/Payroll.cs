namespace M04.Methods.Demos.RefParam;

class Payroll
{
    public static void AddBonus(ref int amount, int bonus)
    {
        amount = amount + bonus;
    }
}
