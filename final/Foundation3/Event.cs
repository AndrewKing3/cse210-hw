public abstract class Event
{
    private string _title;
    private string _description;
    private string _date;
    private string _time;
    private Address _address;


    public Event(string title, string description, string date, string time, Address address)
    {
        _title = title;
        _description = description;
        _date = date;
        _time = time;
        _address = address;
    }

    public abstract string GetEventType();

    public string GetStandardDetails()
    {
        return $"{_title}\n{_description}\nWhen:\n{_date} at {_time}\nWhere:\n{_address.GetAddressString()}";
    }

    public virtual string GetFullInfo()
    {
        return GetStandardDetails() + $"\n{GetEventType()}";
    }

    public string Short()
    {
        return $"{_title}\n{GetEventType()} on {_date}";
    }

    
}