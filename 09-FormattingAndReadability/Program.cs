namespace Prompt09FormattingAndReadability;

class Program
{
    const string PoorlyFormattedCode = """
class receiptPrinter{
static void Print(){
decimal total=10m+5m;
if(total>0){
Console.WriteLine("Total: "+total);}
}}
""";

    const string WellFormattedCode = """
class ReceiptPrinter
{
    static void Print()
    {
        decimal total = 10m + 5m;

        if (total > 0)
        {
            Console.WriteLine($"Total: {total}");
        }
    }
}
""";

    static void Main(string[] args)
    {
        Console.WriteLine("Formatting and Readability");
        Console.WriteLine();

        Console.WriteLine("Poorly formatted example:");
        Console.WriteLine(PoorlyFormattedCode);
        Console.WriteLine();
        Console.WriteLine("Refactored example:");
        Console.WriteLine(WellFormattedCode);
        Console.WriteLine();
        Console.WriteLine("Executable clean version:");
        PrintReceiptTotal(10m, 5m);
    }

    static void PrintReceiptTotal(decimal itemPrice, decimal shippingFee)
    {
        // Consistent formatting lets readers see structure immediately instead of decoding layout first.
        decimal total = itemPrice + shippingFee;

        if (total > 0)
        {
            Console.WriteLine($"Total: {total:C}");
        }
    }
}
