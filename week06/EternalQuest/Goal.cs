// Base class for every kind of goal. It holds what all goals share
// (name, description, points) and defines the behavior each derived
// goal type overrides.
public abstract class Goal
{
    private string _shortName;
    private string _description;
    private int _points;

    public Goal(string shortName, string description, int points)
    {
        _shortName = shortName;
        _description = description;
        _points = points;
    }

    public string GetShortName()
    {
        return _shortName;
    }

    public string GetDescription()
    {
        return _description;
    }

    public int GetPoints()
    {
        return _points;
    }

    // Records one event for this goal and returns the points earned
    // (can be negative for a bad-habit goal).
    public abstract int RecordEvent();

    public abstract bool IsComplete();

    // The text shown when goals are listed, e.g. "[ ] Run (Run a mile)".
    public virtual string GetDetailsString()
    {
        string checkbox = IsComplete() ? "[X]" : "[ ]";
        return $"{checkbox} {_shortName} ({_description})";
    }

    // One line used to save the goal to a file, e.g.
    // "SimpleGoal:Run|Run a marathon|1000|False"
    public abstract string GetStringRepresentation();
}
