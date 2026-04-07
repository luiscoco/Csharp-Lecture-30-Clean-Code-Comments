namespace Prompt03RemoveRedundantComments;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Remove Redundant Comments");
        Console.WriteLine();

        decimal totalWithNoise = CalculateInvoiceTotalWithRedundantComments();
        Console.WriteLine($"Before refactor: {totalWithNoise:C}");

        decimal totalAfterRefactor = CalculateInvoiceTotalCleanly();
        Console.WriteLine($"After refactor: {totalAfterRefactor:C}");
    }

    static decimal CalculateInvoiceTotalWithRedundantComments()
    {
        // Create a variable to store the price.
        decimal price = 80m;

        // Create a variable to store the tax.
        decimal tax = 20m;

        // Add the price and tax together.
        decimal total = price + tax;
        return total;
    }

    static decimal CalculateInvoiceTotalCleanly()
    {
        decimal basePrice = 80m;
        decimal taxAmount = 20m;

        // Fewer comments keep attention on the logic because the names already explain the calculation.
        decimal invoiceTotal = basePrice + taxAmount;
        return invoiceTotal;
    }
}
