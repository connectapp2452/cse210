namespace Week1To6Practice;

public class RepeatableChallenge : Challenge
{
    public RepeatableChallenge(string name, string description, int points)
        : base(name, description, points)
    {
    }

    public override int RecordProgress(PlayerProfile player)
    {
        // PRACTICE: Award the challenge points each time this challenge is recorded.
        return 0;
    }

    public override bool IsComplete()
    {
        // PRACTICE: A repeatable challenge can always be done again.
        return false;
    }

    public override string GetSaveData()
    {
        // PRACTICE: Return all information needed to rebuild this challenge later.
        return "RepeatableChallenge:TODO";
    }
}
