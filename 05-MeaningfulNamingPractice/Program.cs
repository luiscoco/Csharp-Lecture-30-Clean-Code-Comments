namespace Prompt05MeaningfulNamingPractice;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Meaningful Naming Practice");
        Console.WriteLine();

        // These names explain the data clearly, so extra comments like "store the customer's name" would add no value.
        decimal totalPrice = 249.99m;
        string customerName = "Ava Johnson";
        bool isActive = true;

        Console.WriteLine($"Customer name: {customerName}");
        Console.WriteLine($"Total price: {totalPrice:C}");
        Console.WriteLine($"Is active: {isActive}");
    }
}
