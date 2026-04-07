namespace Prompt06SmallFunctionsRule;

class Program
{
    const decimal TaxRate = 0.08m;
    const decimal FreeShippingThreshold = 50m;
    const decimal ShippingFee = 7.50m;

    static void Main(string[] args)
    {
        Console.WriteLine("Small Functions Rule");
        Console.WriteLine();

        List<OrderItem> orderItems = new()
        {
            new("Notebook", 2, 6.50m),
            new("Pens", 3, 1.20m),
            new("Backpack", 1, 24.99m)
        };

        Console.WriteLine("Large function version:");
        ProcessOrderWithLargeFunction(orderItems);
        Console.WriteLine();
        Console.WriteLine("Refactored version:");
        ProcessOrderWithSmallFunctions(orderItems);
    }

    static void ProcessOrderWithLargeFunction(List<OrderItem> orderItems)
    {
        decimal subtotal = 0m;
        foreach (OrderItem orderItem in orderItems)
        {
            subtotal += orderItem.Quantity * orderItem.UnitPrice;
        }

        decimal tax = subtotal * TaxRate;
        decimal shipping = subtotal >= FreeShippingThreshold ? 0m : ShippingFee;
        decimal total = subtotal + tax + shipping;

        Console.WriteLine($"Subtotal: {subtotal:C}");
        Console.WriteLine($"Tax: {tax:C}");
        Console.WriteLine($"Shipping: {shipping:C}");
        Console.WriteLine($"Total: {total:C}");
    }

    static void ProcessOrderWithSmallFunctions(List<OrderItem> orderItems)
    {
        decimal subtotal = CalculateSubtotal(orderItems);
        decimal tax = CalculateTax(subtotal);
        decimal shipping = CalculateShipping(subtotal);
        decimal total = subtotal + tax + shipping;

        // Breaking work into single-purpose methods makes changes safer because each rule has one clear home.
        PrintOrderSummary(subtotal, tax, shipping, total);
    }

    static decimal CalculateSubtotal(List<OrderItem> orderItems)
    {
        decimal subtotal = 0m;
        foreach (OrderItem orderItem in orderItems)
        {
            subtotal += orderItem.Quantity * orderItem.UnitPrice;
        }

        return subtotal;
    }

    static decimal CalculateTax(decimal subtotal) => subtotal * TaxRate;

    static decimal CalculateShipping(decimal subtotal) =>
        subtotal >= FreeShippingThreshold ? 0m : ShippingFee;

    static void PrintOrderSummary(decimal subtotal, decimal tax, decimal shipping, decimal total)
    {
        Console.WriteLine($"Subtotal: {subtotal:C}");
        Console.WriteLine($"Tax: {tax:C}");
        Console.WriteLine($"Shipping: {shipping:C}");
        Console.WriteLine($"Total: {total:C}");
    }
}

record OrderItem(string Name, int Quantity, decimal UnitPrice);
