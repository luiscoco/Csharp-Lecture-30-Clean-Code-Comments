namespace Prompt13CodeReviewExercise;

class Program
{
    const decimal VipDiscountRate = 0.10m;
    const decimal FreeShippingThreshold = 100m;
    const decimal ShippingFee = 10m;

    const string CodeUnderReview = """
decimal Calc(int a,int b,bool vip){
decimal t=a+b;
if(vip){t=t-(t*.1m);}
if(t>100){Console.WriteLine("free");}else{Console.WriteLine("pay 10");}
Console.WriteLine(t);}
""";

    static void Main(string[] args)
    {
        Console.WriteLine("Code Review Exercise");
        Console.WriteLine();

        Console.WriteLine("Code under review:");
        Console.WriteLine(CodeUnderReview);
        Console.WriteLine();
        Console.WriteLine("Review comments:");
        PrintReviewComments();
        Console.WriteLine();
        Console.WriteLine("Corrected version output:");
        PrintOrderSummary(itemPrice: 80m, shippingBasePrice: 30m, isVipCustomer: true);
    }

    static void PrintReviewComments()
    {
        Console.WriteLine("1. Calc, a, and b are vague names that hide the business meaning.");
        Console.WriteLine("2. The method mixes calculation and printing, which makes testing harder.");
        Console.WriteLine("3. Values like 0.1, 100, and 10 are magic numbers.");
        Console.WriteLine("4. The cramped formatting slows down code review and maintenance.");
    }

    static void PrintOrderSummary(decimal itemPrice, decimal shippingBasePrice, bool isVipCustomer)
    {
        decimal subtotal = itemPrice + shippingBasePrice;
        decimal discountedSubtotal = ApplyVipDiscount(subtotal, isVipCustomer);
        decimal shippingCost = CalculateShipping(discountedSubtotal);

        Console.WriteLine($"Subtotal: {subtotal:C}");
        Console.WriteLine($"Discounted subtotal: {discountedSubtotal:C}");
        Console.WriteLine($"Shipping cost: {shippingCost:C}");
        Console.WriteLine($"Final total: {discountedSubtotal + shippingCost:C}");
    }

    static decimal ApplyVipDiscount(decimal subtotal, bool isVipCustomer)
    {
        return isVipCustomer ? subtotal * (1 - VipDiscountRate) : subtotal;
    }

    static decimal CalculateShipping(decimal subtotal)
    {
        return subtotal >= FreeShippingThreshold ? 0m : ShippingFee;
    }
}
