namespace Prompt10CleanConditionalLogic;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Clean Conditional Logic");
        Console.WriteLine();

        ShowScenario(isLoggedIn: true, hasPaidSubscription: true, isAccountSuspended: false);
        Console.WriteLine();
        ShowScenario(isLoggedIn: true, hasPaidSubscription: false, isAccountSuspended: false);
    }

    static void ShowScenario(bool isLoggedIn, bool hasPaidSubscription, bool isAccountSuspended)
    {
        string nestedResult = GetAccessMessageWithNestedIfs(isLoggedIn, hasPaidSubscription, isAccountSuspended);
        string cleanResult = GetAccessMessage(isLoggedIn, hasPaidSubscription, isAccountSuspended);

        Console.WriteLine($"Nested version: {nestedResult}");
        Console.WriteLine($"Refactored version: {cleanResult}");
    }

    static string GetAccessMessageWithNestedIfs(bool isLoggedIn, bool hasPaidSubscription, bool isAccountSuspended)
    {
        if (isLoggedIn)
        {
            if (hasPaidSubscription)
            {
                if (!isAccountSuspended)
                {
                    return "Access granted";
                }

                return "Account suspended";
            }

            return "Subscription required";
        }

        return "Please log in";
    }

    static string GetAccessMessage(bool isLoggedIn, bool hasPaidSubscription, bool isAccountSuspended)
    {
        if (!isLoggedIn)
        {
            return "Please log in";
        }

        if (isAccountSuspended)
        {
            return "Account suspended";
        }

        if (!hasPaidSubscription)
        {
            return "Subscription required";
        }

        // Guard clauses flatten the logic so the successful path stands out immediately.
        return "Access granted";
    }
}
