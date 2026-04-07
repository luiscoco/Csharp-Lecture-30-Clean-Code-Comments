namespace Prompt04AvoidCommentedOutCode;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Avoid Commented-Out Code");
        Console.WriteLine();

        decimal shippingFromCommentedOutExample = CalculateShippingWithCommentedOutCode(120m);
        decimal refactoredShipping = CalculateShippingCleanly(40m);

        Console.WriteLine($"Commented-out version example for a 120.00 order: {shippingFromCommentedOutExample:C}");
        Console.WriteLine($"Refactored version for a 40.00 order: {refactoredShipping:C}");
    }

    static decimal CalculateShippingWithCommentedOutCode(decimal orderTotal)
    {
        // Previous experiments should live in version control so the file only shows the rule that is active today.
        // if (orderTotal > 100m)
        // {
        //     return 0m;
        // }
        // return 15m;

        return CalculateShippingCleanly(orderTotal);
    }

    static decimal CalculateShippingCleanly(decimal orderTotal)
    {
        const decimal FreeShippingThreshold = 100m;
        const decimal StandardShippingFee = 15m;

        return orderTotal >= FreeShippingThreshold ? 0m : StandardShippingFee;
    }
}
