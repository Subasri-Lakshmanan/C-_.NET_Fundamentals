// This file shows a compile error from the slides.
// It is excluded from the build (see the .csproj file).

class Bill
{
    public static int Calculate(int amount) { return amount; }
    public static double Calculate(int amount) { return amount; }
}
