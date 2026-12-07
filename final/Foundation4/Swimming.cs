
public class Swimming : Activity
{
    private double _laps;

    public Swimming(string date, double length, double laps): base(date, length)
    {
        _laps = laps;
    }

    public override string GetActivityType()
    {
        return "Swimming";
    }

    public override double GetDistance()
    {
        return _laps*50/1000;
    }

    public override double GetPace()
    {
        return GetLength()/GetDistance();
    }

    public override double GetSpeed()
    {
        return GetDistance()*60/GetLength();
    }
}
