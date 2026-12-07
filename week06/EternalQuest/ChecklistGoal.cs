
public class ChecklistGoal : Goal
{
    private int _requiredCount;
    private int _completedCount;
    private int _bonus;

    public ChecklistGoal(
        string name,
        string description,
        int points,
        int requiredCount,
        int bonus,
        int completedCount = 0)
        : base(name, description, points)
    {
        _requiredCount = requiredCount;
        _bonus = bonus;

        if (requiredCount < 1)
        {
            throw new System.ArgumentException(
                "Required count must be at least 1.");
        }

        if (completedCount < 0 || completedCount > requiredCount)
        {
            throw new System.ArgumentException(
                "Completed count is invalid.");
        }

        _completedCount = completedCount;
    }

    public override int RecordEvent()
    {
        if (!IsComplete())
        {
            _completedCount++;
            return GetPoints();
        }

        return 0;
    }

    public override bool IsComplete()
    {
        return _completedCount >= _requiredCount;
    }

    public override string GetDetailsString()
    {
        string status = IsComplete() ? "X" : " ";

        return $"[{status}] {GetName()} ({GetDescription()}) " +
               $"Completed {_completedCount}/{_requiredCount} times";
    }

    public override string GetStringRepresentation()
    {
        return $"ChecklistGoal|{GetName()}|{GetDescription()}|" +
               $"{GetPoints()}|{_requiredCount}|{_completedCount}|{_bonus}";
    }

    public int GetBonus()
    {
        return _bonus;
    }
}
