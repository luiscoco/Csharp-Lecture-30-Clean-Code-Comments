namespace Prompt15FinalCleanCodeProject;

class Program
{
    const decimal GroupDiscountRate = 0.15m;
    const int GroupDiscountParticipantCount = 3;
    const decimal MaterialsFee = 12m;
    const decimal ServiceFee = 5m;

    static void Main(string[] args)
    {
        Console.WriteLine("Final Clean Code Project: Workshop Registration");
        Console.WriteLine();

        List<WorkshopRegistration> registrations = new()
        {
            new("Ana", "Clean Code Basics", 85m),
            new("Luis", "Clean Code Basics", 85m),
            new("Marta", "Clean Code Basics", 85m)
        };

        RegistrationSummary summary = CreateSummary(registrations);

        Console.WriteLine($"Participants: {registrations.Count}");
        Console.WriteLine($"Workshop: {registrations[0].WorkshopName}");
        PrintSummary(summary);
    }

    static RegistrationSummary CreateSummary(List<WorkshopRegistration> registrations)
    {
        decimal subtotal = CalculateSubtotal(registrations);
        decimal discountAmount = CalculateGroupDiscount(registrations.Count, subtotal);
        decimal materialsCost = CalculateMaterialsCost(registrations.Count);
        decimal serviceFee = CalculateServiceFee(subtotal - discountAmount);
        decimal finalTotal = subtotal - discountAmount + materialsCost + serviceFee;

        return new RegistrationSummary(subtotal, discountAmount, materialsCost, serviceFee, finalTotal);
    }

    static decimal CalculateSubtotal(List<WorkshopRegistration> registrations)
    {
        decimal subtotal = 0m;

        foreach (WorkshopRegistration registration in registrations)
        {
            subtotal += registration.Price;
        }

        return subtotal;
    }

    static decimal CalculateGroupDiscount(int participantCount, decimal subtotal)
    {
        return participantCount >= GroupDiscountParticipantCount ? subtotal * GroupDiscountRate : 0m;
    }

    static decimal CalculateMaterialsCost(int participantCount)
    {
        return participantCount * MaterialsFee;
    }

    static decimal CalculateServiceFee(decimal discountedSubtotal)
    {
        // The fee is applied after discounts so the receipt reflects the true amount being processed.
        return discountedSubtotal > 0m ? ServiceFee : 0m;
    }

    static void PrintSummary(RegistrationSummary summary)
    {
        Console.WriteLine($"Subtotal: {summary.Subtotal:C}");
        Console.WriteLine($"Group discount: {summary.DiscountAmount:C}");
        Console.WriteLine($"Materials fee: {summary.MaterialsCost:C}");
        Console.WriteLine($"Service fee: {summary.ServiceFee:C}");
        Console.WriteLine($"Final total: {summary.FinalTotal:C}");
    }
}

record WorkshopRegistration(string ParticipantName, string WorkshopName, decimal Price);

record RegistrationSummary(
    decimal Subtotal,
    decimal DiscountAmount,
    decimal MaterialsCost,
    decimal ServiceFee,
    decimal FinalTotal);
