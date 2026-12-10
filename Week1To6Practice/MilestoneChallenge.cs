namespace Week1To6Practice;

public class MilestoneChallenge : Challenge
{
    // PRACTICE: Add private information for current progress, target, and finishing bonus.

    public MilestoneChallenge(
        string name,
        string description,
        int points,
        int target,
        int bonus)
        : base(name, description, points)
    {
        // PRACTICE: Store the target and bonus; initialize progress to zero.
    }

    public override int RecordProgress(PlayerProfile player)
    {
        // PRACTICE: Increase progress and include the bonus only when reaching the target.
        return 0;
    }

    public override bool IsComplete()
    {
        // PRACTICE: Compare current progress with the target.
        return false;
    }

    public override string GetDetailsText()
    {
        // PRACTICE: Override the shared details to include current progress and target.
        return base.GetDetailsText();
    }

    public override string GetSaveData()
    {
        // PRACTICE: Return all information needed to rebuild this challenge later.
        return "MilestoneChallenge:TODO";
    }
}
