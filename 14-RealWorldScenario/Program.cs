namespace Prompt14RealWorldScenario;

class Program
{
    const decimal LoyaltyDiscountRate = 0.10m;
    const decimal FreeShippingThreshold = 75m;
    const decimal ShippingFee = 8m;

    static void Main(string[] args)
    {
        Console.WriteLine("Real-World Scenario: Order Process");
        Console.WriteLine();

        string customerName = "Jordan Lee";
        bool isLoyaltyMember = true;

        List<OrderItem> orderItems = new()
        {
            new("Notebook", 2, 12.50m),
            new("Desk Lamp", 1, 28.00m),
            new("Planner", 1, 15.00m)
        };

        PrintOrderReceipt(customerName, isLoyaltyMember, orderItems);
    }

    static void PrintOrderReceipt(string customerName, bool isLoyaltyMember, List<OrderItem> orderItems)
    {
        decimal subtotal = CalculateSubtotal(orderItems);
        decimal discountAmount = CalculateLoyaltyDiscount(subtotal, isLoyaltyMember);
        decimal shippingCost = CalculateShipping(subtotal - discountAmount);
        decimal finalTotal = subtotal - discountAmount + shippingCost;

        Console.WriteLine($"Customer: {customerName}");
        Console.WriteLine($"Loyalty member: {isLoyaltyMember}");
        Console.WriteLine($"Items: {GetItemSummary(orderItems)}");
        Console.WriteLine($"Subtotal: {subtotal:C}");
        Console.WriteLine($"Discount: {discountAmount:C}");
        Console.WriteLine($"Shipping: {shippingCost:C}");
        Console.WriteLine($"Final total: {finalTotal:C}");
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

    static decimal CalculateLoyaltyDiscount(decimal subtotal, bool isLoyaltyMember)
    {
        return isLoyaltyMember ? subtotal * LoyaltyDiscountRate : 0m;
    }

    static decimal CalculateShipping(decimal discountedSubtotal)
    {
        // Centralizing the shipping rule prevents duplicated checkout logic from drifting apart later.
        return discountedSubtotal >= FreeShippingThreshold ? 0m : ShippingFee;
    }

    static string GetItemSummary(List<OrderItem> orderItems)
    {
        return string.Join(", ", orderItems.Select(orderItem => $"{orderItem.Name} x{orderItem.Quantity}"));
    }
}

record OrderItem(string Name, int Quantity, decimal UnitPrice);
