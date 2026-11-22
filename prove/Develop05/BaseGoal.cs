using System.Reflection.Metadata.Ecma335;
using System.Runtime.CompilerServices;

public abstract class BaseGoal
{
    private string _name;
    private string _description;
    private int _value;
    private string _goalType;

    public BaseGoal(string name, string descrition, int value, string goalType)
    {
        _name = name;
        _description = descrition;
        _value = value;
        _goalType = goalType;
    }

    public BaseGoal(string goalType)
    {
        SetName();
        SetDescrition();
        SetValue();
        _goalType = goalType;

    }

    private void SetName()
    {
        Console.Write("What is the name of your goal?  ");
        _name = Console.ReadLine();
    }

    private void SetDescrition()
    {
        Console.Write("What is the descrition for the goal?  ");
        _description = Console.ReadLine();
    }

    private void SetValue()
    {
        Console.Write("How many points is it worth?  ");
        _value = int.Parse(Console.ReadLine());
    }

    public virtual String GetString()
    {
        return $"{_value} points - {_name}: {_description} ({_goalType}) ";
    }

    public abstract void RecordEvent();
    public virtual int GetPoints()
    {
        return _value;
    }

    public virtual string GetFileString()
    {
        return $"{_name}#{_description}#{_value}#{_goalType}";
    }


}