
public class Outdoor : Event
{
    private string _weather;

    public Outdoor(string title, string description, string date, string time, Address address, string weather) : base(title,description,date,time,address)
    {
        _weather = weather;
    }

    public override string GetEventType()
    {
        return "Outdoor Gathering";
    }

    public override string GetFullInfo()
    {
        return $"{base.GetFullInfo()}\nWeather looks to be {_weather}";
    }
}