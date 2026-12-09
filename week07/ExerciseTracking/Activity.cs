using System;

// Base class: holds what every activity shares (date and length in minutes).
public abstract class Activity
{
    private DateTime _date;
    private int _minutes;

    public Activity(DateTime date, int minutes)
    {
        _date = date;
        _minutes = minutes;
    }

    public DateTime GetDate()
    {
        return _date;
    }

    public int GetMinutes()
    {
        return _minutes;
    }

    // Each derived activity overrides these with its own calculations.
    public abstract double GetDistance();
    public abstract double GetSpeed();
    public abstract double GetPace();

    // Name shown in the summary, e.g. "Running".
    public abstract string GetActivityName();

    // Available to every activity; uses the overridden methods above.
    public virtual string GetSummary()
    {
        return $"{_date:dd MMM yyyy} {GetActivityName()} ({_minutes} min): " +
               $"Distance {GetDistance():0.0} miles, " +
               $"Speed {GetSpeed():0.0} mph, " +
               $"Pace: {GetPace():0.00} min per mile";
    }
}
