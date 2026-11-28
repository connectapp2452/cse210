namespace Mindfulness;

public abstract class Activity
{
    private readonly string _name;
    private readonly string _description;
    private int _durationInSeconds;

    protected Activity(string name, string description)
    {
        _name = name;
        _description = description;
    }

    protected int DurationInSeconds => _durationInSeconds;

    public void Run()
    {
        Console.WriteLine($"Welcome to the {_name}.");
        Console.WriteLine();
        Console.WriteLine(_description);
        Console.WriteLine();

        if (!TryReadDuration())
        {
            Console.WriteLine("Activity cancelled.");
            return;
        }

        Console.WriteLine();
        Console.WriteLine("Get ready...");
        ShowSpinner(3);

        PerformActivity();

        Console.WriteLine();
        Console.WriteLine("Good job!");
        ShowSpinner(2);
        Console.WriteLine(
            $"You have completed the {_name} for {_durationInSeconds} seconds.");
        ShowSpinner(2);
    }

    protected abstract void PerformActivity();

    protected string GetNextPrompt(string cycleName, IReadOnlyList<string> prompts)
    {
        return PromptCycle.GetNext(cycleName, prompts);
    }

    protected static void ShowCountdown(string message, int seconds)
    {
        for (int remaining = seconds; remaining > 0; remaining--)
        {
            Console.Write($"\r{message} {remaining} ");
            Thread.Sleep(1000);
        }

        Console.WriteLine();
    }

    protected static void ShowSpinner(int seconds)
    {
        char[] frames = { '|', '/', '-', '\\' };
        DateTime endTime = DateTime.UtcNow.AddSeconds(seconds);
        int frameIndex = 0;

        while (DateTime.UtcNow < endTime)
        {
            Console.Write($"\r{frames[frameIndex]}");
            Thread.Sleep(150);
            frameIndex = (frameIndex + 1) % frames.Length;
        }

        Console.WriteLine("\r \r");
    }

    protected static bool IsDurationComplete(DateTime startTime, int durationInSeconds)
    {
        return (DateTime.UtcNow - startTime).TotalSeconds >= durationInSeconds;
    }

    protected static int GetRemainingSeconds(DateTime startTime, int durationInSeconds)
    {
        double remaining = durationInSeconds - (DateTime.UtcNow - startTime).TotalSeconds;
        return Math.Max(0, (int)Math.Ceiling(remaining));
    }

    private bool TryReadDuration()
    {
        while (true)
        {
            Console.Write("How long, in seconds, would you like for your session? ");
            string response = Console.ReadLine();

            if (response == null)
            {
                return false;
            }

            if (int.TryParse(response, out _durationInSeconds) && _durationInSeconds > 0)
            {
                return true;
            }

            Console.WriteLine("Please enter a whole number greater than zero.");
        }
    }
}
