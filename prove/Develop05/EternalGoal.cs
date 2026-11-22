public class EternalGoal : BaseGoal
{
    private int _progress;
    public EternalGoal(string name, string descrition, int points, string goalType, int progress) : base(name, descrition, points, goalType)
    {
        _progress = progress;
    }
    public EternalGoal(): base("Eternal Goal")
    {
        _progress = 0;
    }

    public override string GetString()
    {
        return $"[{_progress}]{base.GetString()}";
    }

    public override void RecordEvent()
    {
        _progress++;
    }

    public override int GetPoints()
    {
        return base.GetPoints()*_progress;
    }

    public override string GetFileString()
    {
        return base.GetFileString() + $"#{_progress}";
    }
    

}