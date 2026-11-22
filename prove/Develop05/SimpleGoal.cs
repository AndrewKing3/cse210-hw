using System.Runtime.CompilerServices;

class SimpleGoal : BaseGoal
{

    private bool _complete;

    public SimpleGoal(string name, string descrition, int points,string goalType, bool complete) : base(name, descrition, points, goalType)
    {
        _complete = complete;
    }

    public SimpleGoal() : base("Simple Goal")
    {
        _complete = false;
    }

    public override string GetString()
    {
        string completeString = " ";
        if (_complete)
            completeString = "X";

        return $"[{completeString}]{base.GetString()}";
    }

    public override void RecordEvent()
    {
        _complete = true;
    }

    public override int GetPoints()
    {
        int points = 0;
        if (_complete)
        {
            points = base.GetPoints();
        }
        return points;
    }

    public override string GetFileString()
    {
        return base.GetFileString() + $"#{_complete}";
    }
    
}
