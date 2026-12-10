namespace Week1To6Practice;

public class PlayerProfile
{
    // PRACTICE: Add private information that remembers the player's name and points.
    private string _playerName;
    private int _points;
    // Decide how other classes may safely read or change that information.

    public PlayerProfile(string playerName)
    {
        // PRACTICE: Initialize the player's name and set the starting points.
        _playerName = playerName;   
        _points =0;
    }

    public string GetSummary()
    {
        // PRACTICE: Return a friendly summary containing the name and current points.
        return $"Player: {_playerName}, Points: {_points}";
    }

    public void AddPoints(int points)
    {
        // PRACTICE: Update the player's points without exposing the stored number.
        if (points > 0)
        {
            _points+= points;
        }
    }
}
