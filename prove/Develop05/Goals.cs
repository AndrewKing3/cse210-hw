using System.ComponentModel.DataAnnotations.Schema;

public class Goals
{
    private List<BaseGoal> _goals = new List<BaseGoal>();
    private string _filename;

    public Goals()
    {
        
    }

    private void GetFileName()
    {
        Console.Write("What is the filename to read from: ");
        _filename = Console.ReadLine();
    }

    public void AddGoal(BaseGoal goal)
    {
        _goals.Add(goal);
    }

    public void DisplayGoals()
    {
        Console.Clear();
        int listNum = 1;
        foreach (BaseGoal goal in _goals)
        {
            Console.WriteLine($"{listNum}.  {goal.GetString()}");
            listNum ++;
        }
        
    }

    public int GetTotalPoints()
    {
        int total = 0;
        foreach (BaseGoal goal in _goals)
        {
            total = total + goal.GetPoints();
        }
        return total;
    }

    public void RecordEvent()
    {
        int response = 0;
        while (response < 1 || response > _goals.Count())
        {
            DisplayGoals();
            Console.Write("Which goal do you want to update?  ");
            response = int.Parse(Console.ReadLine());
        }
        _goals[response - 1].RecordEvent();
    }

    public void SaveToFile()
    {
        GetFileName();

        using (StreamWriter outputFile = new StreamWriter(_filename))
        {
            foreach (BaseGoal goal in _goals)
            {
                outputFile.WriteLine(goal.GetFileString());
            }
        }

    }

    public void LoadFromFile()
    {
        GetFileName();

        string[] lines = System.IO.File.ReadAllLines(_filename);

        foreach (string line in lines)
        {
            string[] parts = line.Split("#");

            string name = parts[0];
            string description = parts[1];
            int value = int.Parse(parts[2]);
            string goalType = parts[3];
            if(goalType == "Simple Goal")
            {
                bool complete = bool.Parse(parts[4]);
                SimpleGoal simpleGoal = new SimpleGoal(name, description, value, goalType, complete);
                AddGoal(simpleGoal);
            }
            else if (goalType == "Eternal Goal")
            {
                int progress = int.Parse(parts[4]);
                EternalGoal eternalGoal = new EternalGoal(name, description, value, goalType, progress);
                AddGoal(eternalGoal);
            }
            else if (goalType == "CheckList Goal")
            {
                int pointsPer = int.Parse(parts[4]);
                int progress = int.Parse(parts[5]);
                int totalNeeded = int.Parse(parts[6]);
                CheckListGoal checkListGoal = new CheckListGoal(name, description, value, goalType, pointsPer, progress, totalNeeded);
                AddGoal(checkListGoal);
            }
        }

    }
}