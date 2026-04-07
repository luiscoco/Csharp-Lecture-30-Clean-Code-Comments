namespace Prompt12RefactoringChallenge;

class Program
{
    const decimal DiscountThreshold = 50m;
    const decimal DiscountRate = 0.10m;

    const string MessyCode = """
class P{
static void Main(){
int x=0; string n="Mia"; List<int> a=new(){20,30,40}; // make list
for(int i=0;i<a.Count;i++){x=x+a[i];}
if(x>50){Console.WriteLine(n+" gets discount");x=x-(x/10);}
Console.WriteLine("total:"+x);}
}
""";

    static void Main(string[] args)
    {
        Console.WriteLine("Refactoring Challenge");
        Console.WriteLine();

        Console.WriteLine("Messy code:");
        Console.WriteLine(MessyCode);
        Console.WriteLine();
        Console.WriteLine("Refactored version output:");

        List<decimal> itemPrices = new() { 20m, 30m, 40m };
        PrintOrderSummary("Mia", itemPrices);
        Console.WriteLine();
        PrintRefactoringNotes();
    }

    static void PrintOrderSummary(string customerName, List<decimal> itemPrices)
    {
        decimal subtotal = CalculateSubtotal(itemPrices);
        decimal finalTotal = ApplyDiscountIfEligible(subtotal);
        string pricingMessage = GetPricingMessage(subtotal);

        Console.WriteLine($"Customer: {customerName}");
        Console.WriteLine($"Subtotal: {subtotal:C}");
        Console.WriteLine($"Final total: {finalTotal:C}");
        Console.WriteLine(pricingMessage);
    }

    static decimal CalculateSubtotal(List<decimal> itemPrices)
    {
        decimal subtotal = 0m;

        foreach (decimal itemPrice in itemPrices)
        {
            subtotal += itemPrice;
        }

        return subtotal;
    }

    static decimal ApplyDiscountIfEligible(decimal subtotal)
    {
        // The rule lives here so pricing changes do not force edits in printing or looping code.
        return subtotal > DiscountThreshold ? subtotal * (1 - DiscountRate) : subtotal;
    }

    static string GetPricingMessage(decimal subtotal)
    {
        return subtotal > DiscountThreshold ? "Discount applied." : "No discount applied.";
    }

    static void PrintRefactoringNotes()
    {
        Console.WriteLine("Changes made:");
        Console.WriteLine("- Improved vague names like x and n to subtotal and customerName.");
        Console.WriteLine("- Removed unnecessary comments that repeated the code.");
        Console.WriteLine("- Broke one long flow into small functions for subtotal, pricing, and printing.");
        Console.WriteLine("- Applied consistent formatting so the structure is easy to scan.");
    }
}
