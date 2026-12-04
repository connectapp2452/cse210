using System.Globalization;

namespace EternalQuest;

public class GoalManager
{
    private readonly List<Goal> _goals;
    private int _score;

    public GoalManager()
    {
        _goals = new List<Goal>();
        _score = 0;
    }

    public void Start()
    {
        bool finished = false;
        while (!finished)
        {
            Console.WriteLine();
            DisplayPlayerInfo();
            Console.WriteLine("Menu:");
            Console.WriteLine("  1. Create Goal");
            Console.WriteLine("  2. List Goals");
            Console.WriteLine("  3. Save Goals");
            Console.WriteLine("  4. Load Goals");
            Console.WriteLine("  5. Record Event");
            Console.WriteLine("  6. Quit");
            Console.Write("Select a choice: ");

            string choice = Console.ReadLine();
            Console.WriteLine();

            switch (choice)
            {
                case "1":
                    CreateGoal();
                    break;
                case "2":
                    ListGoalDetails();
                    break;
                case "3":
                    SaveGoals();
                    break;
                case "4":
                    LoadGoals();
                    break;
                case "5":
                    RecordEvent();
                    break;
                case "6":
                    finished = true;
                    break;
                default:
                    Console.WriteLine("Please enter a choice from 1 to 6.");
                    break;
            }
        }
    }

    public void DisplayPlayerInfo()
    {
        Console.WriteLine($"You have {_score} points.");
        Console.WriteLine($"Current rank: {GetPlayerRank()}");
    }

    public void ListGoalNames()
    {
        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetName()}");
        }
    }

    public void ListGoalDetails()
    {
        Console.WriteLine("The goals are:");
        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetDetailsString()}");
        }

        if (_goals.Count == 0)
        {
            Console.WriteLine("No goals have been created yet.");
        }
    }

    public void CreateGoal()
    {
        Console.WriteLine("The types of goals are:");
        Console.WriteLine("  1. Simple Goal");
        Console.WriteLine("  2. Eternal Goal");
        Console.WriteLine("  3. Checklist Goal");
        Console.Write("Which type of goal would you like to create? ");

        string typeChoice = Console.ReadLine();
        Console.Write("What is the name of your goal? ");
        string shortName = ReadRequiredText();
        Console.Write("What is a short description of it? ");
        string description = ReadRequiredText();
        int points = ReadPositiveInt("What is the amount of points associated with this goal? ");

        switch (typeChoice)
        {
            case "1":
                _goals.Add(new SimpleGoal(shortName, description, points));
                break;
            case "2":
                _goals.Add(new EternalGoal(shortName, description, points));
                break;
            case "3":
                int target = ReadPositiveInt("How many times does this goal need to be completed? ");
                int bonus = ReadNonnegativeInt("What is the bonus for completing it that many times? ");
                _goals.Add(new ChecklistGoal(shortName, description, points, target, bonus));
                break;
            default:
                Console.WriteLine("Goal was not created because that goal type is not valid.");
                break;
        }
    }

    public void RecordEvent()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("There are no goals to record.");
            return;
        }

        Console.WriteLine("The goals are:");
        ListGoalNames();
        int goalNumber = ReadGoalNumber();
        Goal selectedGoal = _goals[goalNumber - 1];

        int pointsEarned = selectedGoal.RecordEvent();
        _score += pointsEarned;

        if (pointsEarned == 0)
        {
            Console.WriteLine("That goal is already complete, so no points were earned.");
        }
        else
        {
            Console.WriteLine($"Congratulations! You have earned {pointsEarned} points!");
            Console.WriteLine($"You now have {_score} points.");
        }
    }

    public void SaveGoals()
    {
        Console.Write("What is the filename for the goal file? ");
        string fileName = ReadRequiredText();

        using StreamWriter writer = new StreamWriter(fileName);
        writer.WriteLine(_score);
        foreach (Goal goal in _goals)
        {
            writer.WriteLine(goal.GetStringRepresentation());
        }

        Console.WriteLine($"Goals saved to {Path.GetFullPath(fileName)}.");
    }

    public void LoadGoals()
    {
        Console.Write("What is the filename for the goal file? ");
        string fileName = ReadRequiredText();

        if (!File.Exists(fileName))
        {
            Console.WriteLine("That file could not be found.");
            return;
        }

        string[] lines = File.ReadAllLines(fileName);
        if (lines.Length == 0
            || !int.TryParse(lines[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out int score))
        {
            Console.WriteLine("The goal file does not start with a valid score.");
            return;
        }

        List<Goal> loadedGoals = new List<Goal>();
        for (int i = 1; i < lines.Length; i++)
        {
            string[] parts = lines[i].Split(':');
            if (parts.Length < 2)
            {
                continue;
            }

            Goal goal = CreateGoalFromParts(parts);
            if (goal != null)
            {
                loadedGoals.Add(goal);
            }
        }

        _score = score;
        _goals.Clear();
        _goals.AddRange(loadedGoals);
        Console.WriteLine("Goals loaded successfully.");
    }

    private Goal CreateGoalFromParts(string[] parts)
    {
        try
        {
            if (parts[0] == "SimpleGoal" && parts.Length == 5)
            {
                return new SimpleGoal(
                    parts[1],
                    parts[2],
                    int.Parse(parts[3]),
                    bool.Parse(parts[4]));
            }

            if (parts[0] == "EternalGoal" && parts.Length == 4)
            {
                return new EternalGoal(parts[1], parts[2], int.Parse(parts[3]));
            }

            if (parts[0] == "ChecklistGoal" && parts.Length == 7)
            {
                return new ChecklistGoal(
                    parts[1],
                    parts[2],
                    int.Parse(parts[3]),
                    int.Parse(parts[5]),
                    int.Parse(parts[4]),
                    int.Parse(parts[6]));
            }
        }
        catch (FormatException)
        {
            return null;
        }

        return null;
    }

    private string GetPlayerRank()
    {
        if (_score >= 1000)
        {
            return "Legend";
        }

        if (_score >= 500)
        {
            return "Champion";
        }

        if (_score >= 250)
        {
            return "Hero";
        }

        if (_score >= 100)
        {
            return "Seeker";
        }

        return "Beginner";
    }

    private string ReadRequiredText()
    {
        while (true)
        {
            string text = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(text))
            {
                return text.Trim();
            }

            Console.Write("Please enter a value: ");
        }
    }

    private int ReadPositiveInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine(), out int value) && value > 0)
            {
                return value;
            }

            Console.WriteLine("Please enter a whole number greater than zero.");
        }
    }

    private int ReadNonnegativeInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine(), out int value) && value >= 0)
            {
                return value;
            }

            Console.WriteLine("Please enter zero or a positive whole number.");
        }
    }

    private int ReadGoalNumber()
    {
        while (true)
        {
            Console.Write("Which goal did you accomplish? ");
            if (int.TryParse(Console.ReadLine(), out int goalNumber)
                && goalNumber >= 1
                && goalNumber <= _goals.Count)
            {
                return goalNumber;
            }

            Console.WriteLine("Please enter a number for one of the listed goals.");
        }
    }
}
