public class CheckListGoal : BaseGoal
{
    
    private int _pointsPer;
    private int _progress;
    private int _totalNeeded;

    public CheckListGoal(string name, string descrition, int points, string goalType, int pointsPer, int progress, int totalNeeded) : base(name, descrition, points, goalType)
    {
        _pointsPer = pointsPer;
        _progress = progress;
        _totalNeeded = totalNeeded;
    }

    public CheckListGoal() : base("CheckList Goal")
    {
        SetTotalNeeded();
        SetBounus();
    }

    private void SetBounus()
    {
        Console.Write("How Many points per?  ");
        _pointsPer = int.Parse(Console.ReadLine());
    }

    private void SetTotalNeeded()
    {
        Console.Write("How Many times will you do this?  ");
        _totalNeeded = int.Parse(Console.ReadLine());
    }

    public override string GetString()
    {
        return $"[{_progress}/{_totalNeeded}]{base.GetString()}";
    }

    public override void RecordEvent()
    {

        if (_progress >= _totalNeeded)
        {
            Console.WriteLine("This goal is already completed");
        }
        else
        {
           _progress++; 
        }
        
    }

    public override int GetPoints()
    {
        int points = _progress*_pointsPer;
        if (_progress >= _totalNeeded)
        {
            points = points + base.GetPoints();
        }
        return points;
    }

    public override string GetFileString()
    {
        return base.GetFileString() + $"#{_pointsPer}#{_progress}#{_totalNeeded}";
    }
}
