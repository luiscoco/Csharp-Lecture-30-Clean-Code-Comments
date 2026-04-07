namespace Prompt08MagicNumbers;

class Program
{
    // Naming the rule turns an unexplained number into clear business intent.
    const int AdultAge = 18;

    static void Main(string[] args)
    {
        Console.WriteLine("Magic Numbers");
        Console.WriteLine();

        int applicantAge = 20;
        bool canCreateAccountWithMagicNumber = applicantAge >= 18;
        bool canCreateAccountWithConstant = applicantAge >= AdultAge;

        Console.WriteLine($"With magic number: {canCreateAccountWithMagicNumber}");
        Console.WriteLine($"With constant: {canCreateAccountWithConstant}");
    }
}
