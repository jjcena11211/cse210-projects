// EXTRA (exceeding requirements): a "bad habit" goal. Recording it
// takes points away, e.g. "Skipped exercise: -50 points".
// The points are entered as a positive number and subtracted.
public class NegativeGoal : Goal
{
    private int _timesSlipped;

    public NegativeGoal(string shortName, string description, int points)
        : base(shortName, description, points)
    {
        _timesSlipped = 0;
    }

    // Used when loading a saved goal.
    public NegativeGoal(string shortName, string description, int points, int timesSlipped)
        : base(shortName, description, points)
    {
        _timesSlipped = timesSlipped;
    }

    public override int RecordEvent()
    {
        _timesSlipped++;
        Console.WriteLine("Oops! That bad habit costs you points. You can do better next time!");
        return -GetPoints();
    }

    public override bool IsComplete()
    {
        return false;
    }

    public override string GetDetailsString()
    {
        return $"[!] {GetShortName()} ({GetDescription()}) -- Bad habit, -{GetPoints()} points each time. Slipped {_timesSlipped} time(s)";
    }

    public override string GetStringRepresentation()
    {
        return $"NegativeGoal:{GetShortName()}|{GetDescription()}|{GetPoints()}|{_timesSlipped}";
    }
}
