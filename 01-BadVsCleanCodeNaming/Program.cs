namespace Prompt01BadVsCleanCodeNaming;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Bad vs Clean Code: Naming");
        Console.WriteLine();

        ShowBadExample();
        Console.WriteLine();
        ShowCleanExample();
    }

    static void ShowBadExample()
    {
        int d = 30;
        Console.WriteLine($"Bad example: d = {d}");
    }

    static void ShowCleanExample()
    {
        // The name explains the meaning of the value, so readers do not have to guess what 30 refers to.
        int numberOfDaysUntilProjectDeadline = 30;
        Console.WriteLine($"Clean example: numberOfDaysUntilProjectDeadline = {numberOfDaysUntilProjectDeadline}");
    }
}
