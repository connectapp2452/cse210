namespace Week1To6Practice;

public class OneTimeChallenge : Challenge
{
    // PRACTICE: Add private information to remember whether this challenge is finished.
    private bool _isFinished;

    public OneTimeChallenge(string name, string description, int points)
        : base(name, description, points)
    {
        // PRACTICE: A new one-time challenge should start unfinished.
        _isFinished = false;34-5334 
    }

    public override int RecordProgress(PlayerProfile player)
    {
        // PRACTICE: Complete only once, add points to player, and return points earned.
        return 0;
    }

    public override bool IsComplete()
    {
        // PRACTICE: Report whether this challenge has already been completed.
        return false;
    }

    public override string GetSaveData()
    {
        // PRACTICE: Return all information needed to rebuild this challenge later.
        return "OneTimeChallenge:TODO";
    }
}
