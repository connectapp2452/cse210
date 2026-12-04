namespace EternalQuest;

class Program
{
    static void Main(string[] args)
    {
        // Creativity: the game includes a player rank that rises as the score grows.
        GoalManager manager = new GoalManager();
        manager.Start();
    }
}
