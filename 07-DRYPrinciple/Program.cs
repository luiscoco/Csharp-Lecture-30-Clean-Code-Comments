namespace Prompt07DRYPrinciple;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("DRY Principle");
        Console.WriteLine();

        Console.WriteLine("Before refactor:");
        PrintDiscountsWithDuplication();
        Console.WriteLine();
        Console.WriteLine("After refactor:");
        PrintDiscountsWithReusableMethod();
    }

    static void PrintDiscountsWithDuplication()
    {
        decimal discountRate = 0.10m;
        decimal laptopPrice = 1200m;
        decimal monitorPrice = 300m;
        decimal keyboardPrice = 80m;

        decimal discountedLaptopPrice = laptopPrice - (laptopPrice * discountRate);
        decimal discountedMonitorPrice = monitorPrice - (monitorPrice * discountRate);
        decimal discountedKeyboardPrice = keyboardPrice - (keyboardPrice * discountRate);

        Console.WriteLine($"Laptop: {discountedLaptopPrice:C}");
        Console.WriteLine($"Monitor: {discountedMonitorPrice:C}");
        Console.WriteLine($"Keyboard: {discountedKeyboardPrice:C}");
    }

    static void PrintDiscountsWithReusableMethod()
    {
        const decimal DiscountRate = 0.10m;

        // DRY keeps the pricing rule in one method, so discount changes happen once instead of everywhere.
        Console.WriteLine($"Laptop: {ApplyDiscount(1200m, DiscountRate):C}");
        Console.WriteLine($"Monitor: {ApplyDiscount(300m, DiscountRate):C}");
        Console.WriteLine($"Keyboard: {ApplyDiscount(80m, DiscountRate):C}");
    }

    static decimal ApplyDiscount(decimal originalPrice, decimal discountRate)
    {
        return originalPrice * (1 - discountRate);
    }
}
