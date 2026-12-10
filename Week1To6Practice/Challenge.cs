namespace Week1To6Practice;

public abstract class Challenge
{
    // PRACTICE: Add private information shared by every kind of challenge:
    // a short name, a description, and how many points one completion earns.

    protected Challenge(string name, string description, int points)
    {
        // PRACTICE: Store the shared information received by this constructor.
    }

    public abstract int RecordProgress(PlayerProfile player);

    public abstract bool IsComplete();

    public virtual string GetDetailsText()
    {
        // PRACTICE: Return a readable status line. Use IsComplete() for its checkbox.
        return "Challenge details are not implemented yet.";
    }

    public abstract string GetSaveData();
}
