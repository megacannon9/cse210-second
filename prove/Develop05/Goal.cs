public abstract class Goal
{
    // Encapsulation: all member variables are private.
    private string _shortName;
    private string _description;
    private int _points;

    public Goal(string name, string description, int points)
    {
        _shortName = name;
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

    // POLYMORPHISM: every kind of goal supplies its own behavior for these.
    public abstract int RecordEvent();                // Returns points earned.
    public abstract bool IsComplete();
    public abstract string GetStringRepresentation(); // Format used when saving.

    // Shared behavior for the goal list. ChecklistGoal overrides this to
    // append its progress count, but the [ ] / [X] checkbox works for every
    // type automatically because it calls the polymorphic IsComplete().
    public virtual string GetDetailsString()
    {
        string checkbox = IsComplete() ? "[X]" : "[ ]";
        return $"{checkbox} {GetShortName()} ({GetDescription()})";
    }
}