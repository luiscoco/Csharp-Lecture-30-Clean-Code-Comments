namespace Prompt11CleanCodeMindset;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Clean Code Mindset: Clarity Over Cleverness");
        Console.WriteLine();

        int testScore = 74;
        string cleverMessage = GetPerformanceMessageCleverly(testScore);
        string clearMessage = GetPerformanceMessageClearly(testScore);

        Console.WriteLine($"Clever version: {cleverMessage}");
        Console.WriteLine($"Clear version: {clearMessage}");
    }

    static string GetPerformanceMessageCleverly(int testScore) =>
        testScore >= 90 ? "Excellent" :
        testScore >= 75 ? "Good" :
        testScore >= 60 ? "Pass" :
        "Needs support";

    static string GetPerformanceMessageClearly(int testScore)
    {
        // Straightforward branches are easier to debug and change than packed expressions.
        if (testScore >= 90)
        {
            return "Excellent";
        }

        if (testScore >= 75)
        {
            return "Good";
        }

        if (testScore >= 60)
        {
            return "Pass";
        }

        return "Needs support";
    }
}
