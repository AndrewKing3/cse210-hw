public abstract class Activity
{
    private string _date;
    private double _length;

    public Activity(string date, double length)
    {
        _date = date;
        _length = length;
    }

    protected double GetLength()
    {
        return _length;
    }

    public abstract string GetActivityType();
    public abstract double GetDistance();
    public abstract double GetSpeed();
    public abstract double GetPace();

    public string GetSummary()
    {
        return $"{_date} {GetActivityType()} ({_length} min): Distance {GetDistance():0.00} km, Speed {GetSpeed():0.00} kph, pace: {GetPace():0.00} min per km";
    }

}