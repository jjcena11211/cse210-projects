// Runs the program: holds the list of goals and the player's score,
// shows the menu, and saves/loads everything to a file.
public class GoalManager
{
    private List<Goal> _goals;
    private int _score;

    // EXTRA: every 1000 points is a new level with a title.
    private const int PointsPerLevel = 1000;
    private static readonly string[] _levelTitles =
    {
        "Novice Quester",
        "Apprentice",
        "Faithful Traveler",
        "Steadfast Warrior",
        "Valiant Hero",
        "Master of Habits",
        "Eternal Champion"
    };

    public GoalManager()
    {
        _goals = new List<Goal>();
        _score = 0;
    }

    public void Start()
    {
        string choice = "";

        while (choice != "6")
        {
            Console.WriteLine();
            DisplayPlayerInfo();
            Console.WriteLine();
            Console.WriteLine("Menu Options:");
            Console.WriteLine("  1. Create New Goal");
            Console.WriteLine("  2. List Goals");
            Console.WriteLine("  3. Save Goals");
            Console.WriteLine("  4. Load Goals");
            Console.WriteLine("  5. Record Event");
            Console.WriteLine("  6. Quit");
            Console.Write("Select a choice from the menu: ");
            choice = Console.ReadLine();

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
                    Console.WriteLine("Goodbye! Keep up the eternal quest.");
                    break;
                default:
                    Console.WriteLine("Please enter a number from 1 to 6.");
                    break;
            }
        }
    }

    public void DisplayPlayerInfo()
    {
        Console.WriteLine($"You have {_score} points.");
        int level = GetLevel(_score);
        int pointsToNext = level * PointsPerLevel - _score;
        Console.WriteLine($"Level {level}: {GetLevelTitle(level)} ({pointsToNext} points to the next level)");
    }

    public void ListGoalNames()
    {
        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"  {i + 1}. {_goals[i].GetShortName()}");
        }
    }

    public void ListGoalDetails()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("You don't have any goals yet.");
            return;
        }

        Console.WriteLine("The goals are:");
        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetDetailsString()}");
        }
    }

    public void CreateGoal()
    {
        Console.WriteLine("The types of Goals are:");
        Console.WriteLine("  1. Simple Goal");
        Console.WriteLine("  2. Eternal Goal");
        Console.WriteLine("  3. Checklist Goal");
        Console.WriteLine("  4. Negative Goal (bad habit that loses points)");
        Console.Write("Which type of goal would you like to create? ");
        string type = Console.ReadLine();

        if (type != "1" && type != "2" && type != "3" && type != "4")
        {
            Console.WriteLine("That is not a valid goal type.");
            return;
        }

        Console.Write("What is the name of your goal? ");
        string name = Console.ReadLine();
        Console.Write("What is a short description of it? ");
        string description = Console.ReadLine();

        string pointsQuestion = type == "4"
            ? "How many points should you lose each time you do it? "
            : "What is the amount of points associated with this goal? ";
        int points = ReadPositiveInt(pointsQuestion);

        switch (type)
        {
            case "1":
                _goals.Add(new SimpleGoal(name, description, points));
                break;
            case "2":
                _goals.Add(new EternalGoal(name, description, points));
                break;
            case "3":
                int target = ReadPositiveInt("How many times does this goal need to be accomplished for a bonus? ");
                int bonus = ReadPositiveInt("What is the bonus for accomplishing it that many times? ");
                _goals.Add(new ChecklistGoal(name, description, points, target, bonus));
                break;
            case "4":
                _goals.Add(new NegativeGoal(name, description, points));
                break;
        }

        Console.WriteLine("Goal created!");
    }

    public void RecordEvent()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("You don't have any goals yet. Create one first.");
            return;
        }

        Console.WriteLine("The goals are:");
        ListGoalNames();
        int index = ReadPositiveInt("Which goal did you accomplish? ") - 1;

        if (index < 0 || index >= _goals.Count)
        {
            Console.WriteLine("That goal number does not exist.");
            return;
        }

        int oldLevel = GetLevel(_score);
        int earned = _goals[index].RecordEvent();
        _score += earned;

        if (earned > 0)
        {
            Console.WriteLine($"Congratulations! You have earned {earned} points!");
        }
        else if (earned < 0)
        {
            Console.WriteLine($"You lost {-earned} points.");
        }
        Console.WriteLine($"You now have {_score} points.");

        int newLevel = GetLevel(_score);
        if (newLevel > oldLevel)
        {
            Console.WriteLine($"*** LEVEL UP! You are now Level {newLevel}: {GetLevelTitle(newLevel)}! ***");
        }
        else if (newLevel < oldLevel)
        {
            Console.WriteLine($"You dropped to Level {newLevel}: {GetLevelTitle(newLevel)}.");
        }
    }

    public void SaveGoals()
    {
        Console.Write("What is the filename for the goal file? ");
        string filename = Console.ReadLine();

        using (StreamWriter outputFile = new StreamWriter(filename))
        {
            // The first line is the score; each line after it is one goal.
            outputFile.WriteLine(_score);
            foreach (Goal goal in _goals)
            {
                outputFile.WriteLine(goal.GetStringRepresentation());
            }
        }

        Console.WriteLine($"Goals saved to {filename}.");
    }

    public void LoadGoals()
    {
        Console.Write("What is the filename for the goal file? ");
        string filename = Console.ReadLine();

        if (!File.Exists(filename))
        {
            Console.WriteLine("That file was not found.");
            return;
        }

        string[] lines = File.ReadAllLines(filename);
        _goals.Clear();
        _score = int.Parse(lines[0]);

        for (int i = 1; i < lines.Length; i++)
        {
            Goal goal = CreateGoalFromLine(lines[i]);
            if (goal != null)
            {
                _goals.Add(goal);
            }
        }

        Console.WriteLine($"Loaded {_goals.Count} goal(s) from {filename}.");
    }

    // Rebuilds a goal object from one saved line, e.g.
    // "ChecklistGoal:Temple|Attend the temple|50|500|10|3"
    private Goal CreateGoalFromLine(string line)
    {
        int colon = line.IndexOf(':');
        if (colon < 0)
        {
            return null;
        }

        string type = line.Substring(0, colon);
        string[] parts = line.Substring(colon + 1).Split('|');

        string name = parts[0];
        string description = parts[1];
        int points = int.Parse(parts[2]);

        switch (type)
        {
            case "SimpleGoal":
                return new SimpleGoal(name, description, points, bool.Parse(parts[3]));
            case "EternalGoal":
                return new EternalGoal(name, description, points);
            case "ChecklistGoal":
                return new ChecklistGoal(name, description, points,
                    int.Parse(parts[4]), int.Parse(parts[3]), int.Parse(parts[5]));
            case "NegativeGoal":
                return new NegativeGoal(name, description, points, int.Parse(parts[3]));
            default:
                return null;
        }
    }

    private int GetLevel(int score)
    {
        if (score < 0)
        {
            return 1;
        }
        return score / PointsPerLevel + 1;
    }

    private string GetLevelTitle(int level)
    {
        int index = Math.Min(level - 1, _levelTitles.Length - 1);
        return _levelTitles[index];
    }

    // Keeps asking until the user types a whole number above zero.
    private int ReadPositiveInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine(), out int value) && value > 0)
            {
                return value;
            }
            Console.WriteLine("Please enter a whole number greater than 0.");
        }
    }
}
