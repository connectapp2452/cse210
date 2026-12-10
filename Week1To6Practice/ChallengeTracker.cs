namespace Week1To6Practice;

public class ChallengeTracker
{
    // PRACTICE: Add private data for one PlayerProfile and a List<Challenge>.

    public ChallengeTracker()
    {
        // PRACTICE: Create the player profile and an empty challenge list.
    }

    public void Start()
    {
        // PRACTICE: Build a menu loop that lets the player create, list, record,
        // save, load, or quit. Use a method for each responsibility.
    }

    public void CreateChallenge()
    {
        // PRACTICE: Ask which kind of challenge to create, gather its details,
        // construct the correct derived class, and add it to the list.
    }

    public void ListChallenges()
    {
        // PRACTICE: Use a loop and GetDetailsText() to display every challenge.
    }

    public void RecordChallenge()
    {
        // PRACTICE: Let the player choose one challenge. Call RecordProgress()
        // through a Challenge reference so the correct override runs.
    }

    public void SaveProgress(string fileName)
    {
        // PRACTICE: Save the player's points and each challenge's save data to text.
    }

    public void LoadProgress(string fileName)
    {
        // PRACTICE: Read the text file, rebuild each correct child type, and restore points.
    }
}
