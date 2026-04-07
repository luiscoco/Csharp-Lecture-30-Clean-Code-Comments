namespace Prompt02CommentsWhyVsWhat;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Comments: Why vs What");
        Console.WriteLine();

        ShowRedundantWhatComment();
        Console.WriteLine();
        ShowMeaningfulWhyComment();
    }

    static void ShowRedundantWhatComment()
    {
        int completedTasks = 4;

        // Bad comment: this repeats what the next line already says.
        // Add 1 to completedTasks.
        completedTasks = completedTasks + 1;

        Console.WriteLine($"Redundant WHAT comment example: completedTasks = {completedTasks}");
    }

    static void ShowMeaningfulWhyComment()
    {
        // Good comment: orders above this amount are reviewed by a person because fraud risk increases sharply at this level.
        const decimal ManualReviewThreshold = 500m;
        decimal orderTotal = 650m;
        bool requiresManualReview = orderTotal >= ManualReviewThreshold;

        Console.WriteLine($"Meaningful WHY comment example: requiresManualReview = {requiresManualReview}");
    }
}
