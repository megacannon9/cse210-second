public class SimpleGoal : Goal
{
    private bool _isComplete;

    public SimpleGoal(string name, string description, int points, bool isComplete = false)
        : base(name, description, points)
    {
        _isComplete = isComplete;
    }

    // Completing it once earns the points; after that it is finished.
    public override int RecordEvent()
    {
        if (_isComplete)
        {
            return 0; // No double-dipping!
        }

        _isComplete = true;
        return GetPoints();
    }

    public override bool IsComplete()
    {
        return _isComplete;
    }

    // GetDetailsString() is intentionally NOT overridden: the base version
    // already shows [ ] / [X] correctly for this class.

    public override string GetStringRepresentation()
    {
        return $"SimpleGoal|{GetShortName()}|{GetDescription()}|{GetPoints()}|{_isComplete}";
    }
}