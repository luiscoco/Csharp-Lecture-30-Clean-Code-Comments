# Lecture 30 Practice Prompts: Clean Code & Comments

This workspace contains 15 beginner-friendly `.NET 10` console applications. Each project focuses on one clean code idea and shows a practical example that can be read, built, and run on its own.

## Solution Structure

Each folder contains a separate console application:

- `01-BadVsCleanCodeNaming`
- `02-CommentsWhyVsWhat`
- `03-RemoveRedundantComments`
- `04-AvoidCommentedOutCode`
- `05-MeaningfulNamingPractice`
- `06-SmallFunctionsRule`
- `07-DRYPrinciple`
- `08-MagicNumbers`
- `09-FormattingAndReadability`
- `10-CleanConditionalLogic`
- `11-CleanCodeMindset`
- `12-RefactoringChallenge`
- `13-CodeReviewExercise`
- `14-RealWorldScenario`
- `15-FinalCleanCodeProject`

The solution file is:

```powershell
dotnet build .\Lecture30CleanCodeExamples.sln -m:1
```

To run one project:

```powershell
dotnet run --project .\01-BadVsCleanCodeNaming\Prompt01BadVsCleanCodeNaming.csproj
```

## Project Guide

### 01. Bad vs Clean Code: Naming

This project compares a vague variable name with a meaningful one.

```csharp
int d = 30;
int numberOfDaysUntilProjectDeadline = 30;
```

The first name forces the reader to guess what `d` means. The second name explains the purpose of the value immediately, which makes the code easier to read and reduces the need for extra comments.

### 02. Comments: Why vs What

This project shows the difference between a redundant comment and a useful one.

```csharp
// Add 1 to completedTasks.
completedTasks = completedTasks + 1;

// Good comment: orders above this amount are reviewed by a person because fraud risk increases sharply at this level.
const decimal ManualReviewThreshold = 500m;
```

The first comment only repeats what the code already says. The second comment explains why the rule exists, which gives the reader business context that is not obvious from the code alone.

### 03. Remove Redundant Comments

This project starts with noisy comments and then shows a cleaner version with better naming.

```csharp
// Create a variable to store the price.
decimal price = 80m;

decimal basePrice = 80m;
decimal taxAmount = 20m;
```

The redundant comments do not teach anything new. After refactoring, the variable names carry the meaning, so the code becomes easier to scan and less cluttered.

### 04. Avoid Commented-Out Code

This project demonstrates why old code should not stay in files as commented-out blocks.

```csharp
// if (orderTotal > 100m)
// {
//     return 0m;
// }
// return 15m;

return orderTotal >= FreeShippingThreshold ? 0m : StandardShippingFee;
```

Commented-out code makes the current logic harder to identify and maintain. Version control is the right place for old experiments because it preserves history without polluting active files.

### 05. Meaningful Naming Practice

This project shows how descriptive names can remove the need for explanatory comments.

```csharp
decimal totalPrice = 249.99m;
string customerName = "Ava Johnson";
bool isActive = true;
```

These names are simple and direct. A reader can understand the data without reading supporting comments or tracing extra logic.

### 06. Small Functions Rule

This project compares one large method with a set of smaller methods that each handle one job.

```csharp
decimal subtotal = CalculateSubtotal(orderItems);
decimal tax = CalculateTax(subtotal);
decimal shipping = CalculateShipping(subtotal);
PrintOrderSummary(subtotal, tax, shipping, total);
```

Splitting the work into small functions makes the program easier to test, modify, and explain. Each function has one responsibility, so changes are more localized.

### 07. DRY Principle

This project shows repeated discount logic and then replaces it with a reusable method.

```csharp
Console.WriteLine($"Laptop: {ApplyDiscount(1200m, DiscountRate):C}");
Console.WriteLine($"Monitor: {ApplyDiscount(300m, DiscountRate):C}");
Console.WriteLine($"Keyboard: {ApplyDiscount(80m, DiscountRate):C}");
```

The method `ApplyDiscount` prevents the same pricing rule from being copied in multiple places. This is the core of DRY: keep shared logic in one place so changes happen once.

### 08. Magic Numbers

This project replaces a hardcoded value with a named constant.

```csharp
const int AdultAge = 18;
bool canCreateAccountWithConstant = applicantAge >= AdultAge;
```

The number `18` may be clear today, but a constant explains its meaning directly. Named constants improve readability and make future changes safer.

### 09. Formatting and Readability

This project shows a poorly formatted example and then a cleaner version with proper spacing and indentation.

```csharp
class receiptPrinter{
static void Print(){
decimal total=10m+5m;
```

```csharp
class ReceiptPrinter
{
    static void Print()
    {
        decimal total = 10m + 5m;
    }
}
```

Formatting does not change what the code does, but it changes how quickly a person can understand structure, intent, and control flow.

### 10. Clean Conditional Logic

This project replaces deeply nested `if` statements with guard clauses.

```csharp
if (!isLoggedIn)
{
    return "Please log in";
}

if (isAccountSuspended)
{
    return "Account suspended";
}
```

Guard clauses flatten the logic and let the main success path stand out. This reduces indentation and makes the decision flow easier to follow.

### 11. Clean Code Mindset: Clarity Over Cleverness

This project compares a compact expression with a more explicit version.

```csharp
static string GetPerformanceMessageCleverly(int testScore) =>
    testScore >= 90 ? "Excellent" :
    testScore >= 75 ? "Good" :
    testScore >= 60 ? "Pass" :
    "Needs support";
```

The clever version is short, but the clearer version is easier to debug and change. Clean code favors readability over showing off compact syntax.

### 12. Refactoring Challenge

This project takes messy code and improves naming, formatting, comments, and structure.

```csharp
decimal finalTotal = ApplyDiscountIfEligible(subtotal);
string pricingMessage = GetPricingMessage(subtotal);
```

The refactored version breaks one crowded block into small steps. The code becomes easier to understand because each method has a clear purpose and the variable names describe the business meaning.

### 13. Code Review Exercise

This project simulates a review by showing problematic code, review comments, and a corrected version.

```csharp
Console.WriteLine("1. Calc, a, and b are vague names that hide the business meaning.");
Console.WriteLine("2. The method mixes calculation and printing, which makes testing harder.");
```

The goal is to practice identifying maintainability issues, not just fixing syntax. It demonstrates how code review should focus on readability, naming, duplication, and separation of concerns.

### 14. Real-World Scenario

This project builds a simple order process with meaningful naming, small functions, minimal comments, and no duplicated rules.

```csharp
decimal subtotal = CalculateSubtotal(orderItems);
decimal discountAmount = CalculateLoyaltyDiscount(subtotal, isLoyaltyMember);
decimal shippingCost = CalculateShipping(subtotal - discountAmount);
```

This example brings several clean code ideas together in a realistic flow. Each pricing rule lives in one place, and the printed receipt is easy to follow.

### 15. Final Clean Code Project

This project is a small final example that combines meaningful naming, small functions, DRY, and named constants.

```csharp
decimal subtotal = CalculateSubtotal(registrations);
decimal discountAmount = CalculateGroupDiscount(registrations.Count, subtotal);
decimal materialsCost = CalculateMaterialsCost(registrations.Count);
decimal serviceFee = CalculateServiceFee(subtotal - discountAmount);
```

The project is intentionally simple, but it demonstrates how clean code scales better when several rules must work together. Business rules are named clearly, repeated logic is extracted, and comments are only used when explaining why a rule exists.

## Summary

These projects are designed to be small enough for beginners to understand quickly while still showing practical clean code habits:

- Use meaningful names.
- Prefer small functions.
- Remove duplication.
- Replace magic numbers with named constants.
- Keep comments focused on why.
- Let formatting support readability.

The examples are intentionally simple so the clean code principles are easy to see without extra framework complexity.
