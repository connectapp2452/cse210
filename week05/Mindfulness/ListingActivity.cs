namespace Mindfulness;

public class ListingActivity : Activity
{
    private static readonly string[] Prompts =
    {
        "Who are people that you appreciate?",
        "What are personal strengths of yours?",
        "Who are people that you have helped this week?",
        "When have you felt the Holy Ghost this month?",
        "Who are some of your personal heroes?"
    };

    public ListingActivity()
        : base(
            "Listing Activity",
            "This activity will help you reflect on the good things in your life by having you list as many things as you can in a certain area.")
    {
    }

    protected override void PerformActivity()
    {
        Console.WriteLine("List as many responses as you can to the following prompt:");
        Console.WriteLine($"--- {GetNextPrompt("listing-prompts", Prompts)} ---");
        DateTime startTime = DateTime.UtcNow;
        int preparationSeconds = Math.Min(3, DurationInSeconds);
        for (int remaining = preparationSeconds; remaining > 0; remaining--)
        {
            if (IsDurationComplete(startTime, DurationInSeconds))
            {
                break;
            }

            Console.Write($"\rYou may begin in {remaining} ");
            Thread.Sleep(1000);
        }

        Console.WriteLine();
        Console.WriteLine("Begin listing items. Press Enter after each item.");

        List<string> responses = new List<string>();
        if (!IsDurationComplete(startTime, DurationInSeconds))
        {
            CollectResponses(startTime, responses);
        }

        Console.WriteLine();
        Console.WriteLine($"You listed {responses.Count} item(s).");
    }

    private void CollectResponses(DateTime startTime, List<string> responses)
    {
        if (Console.IsInputRedirected)
        {
            CollectRedirectedResponses(startTime, responses);
            return;
        }

        string currentResponse = string.Empty;
        while (!IsDurationComplete(startTime, DurationInSeconds))
        {
            int remainingSeconds = GetRemainingSeconds(startTime, DurationInSeconds);
            Console.Write($"\rTime remaining: {remainingSeconds,2}s | {currentResponse}");

            if (!Console.KeyAvailable)
            {
                Thread.Sleep(50);
                continue;
            }

            ConsoleKeyInfo key = Console.ReadKey(true);
            if (key.Key == ConsoleKey.Enter)
            {
                if (!string.IsNullOrWhiteSpace(currentResponse))
                {
                    responses.Add(currentResponse.Trim());
                    currentResponse = string.Empty;
                }
            }
            else if (key.Key == ConsoleKey.Backspace && currentResponse.Length > 0)
            {
                currentResponse = currentResponse.Substring(0, currentResponse.Length - 1);
            }
            else if (!char.IsControl(key.KeyChar))
            {
                currentResponse += key.KeyChar;
            }
        }

        if (!string.IsNullOrWhiteSpace(currentResponse))
        {
            responses.Add(currentResponse.Trim());
        }

        Console.WriteLine();
    }

    private void CollectRedirectedResponses(DateTime startTime, List<string> responses)
    {
        while (!IsDurationComplete(startTime, DurationInSeconds))
        {
            Console.Write("Item (blank line to finish): ");
            string response = Console.ReadLine();
            if (response == null || string.IsNullOrWhiteSpace(response))
            {
                break;
            }

            responses.Add(response.Trim());
        }
    }
}
