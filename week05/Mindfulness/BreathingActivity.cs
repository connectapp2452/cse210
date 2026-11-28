namespace Mindfulness;

public class BreathingActivity : Activity
{
    public BreathingActivity()
        : base(
            "Breathing Activity",
            "This activity will help you relax by walking you through breathing in and out slowly. Clear your mind and focus on your breathing.")
    {
    }

    protected override void PerformActivity()
    {
        DateTime startTime = DateTime.UtcNow;
        bool breatheIn = true;

        while (!IsDurationComplete(startTime, DurationInSeconds))
        {
            string message = breatheIn ? "Breathe in..." : "Breathe out...";
            int phaseSeconds = Math.Min(4, GetRemainingSeconds(startTime, DurationInSeconds));
            ShowTimedCountdown(message, phaseSeconds, startTime);
            breatheIn = !breatheIn;
        }
    }

    private void ShowTimedCountdown(string message, int seconds, DateTime activityStart)
    {
        for (int remaining = seconds; remaining > 0; remaining--)
        {
            if (IsDurationComplete(activityStart, DurationInSeconds))
            {
                return;
            }

            Console.Write($"\r{message} {remaining} ");
            Thread.Sleep(1000);
        }

        Console.WriteLine();
    }
}
