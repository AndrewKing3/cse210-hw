using System;

class Program
{
    static void Main(string[] args)
    {


        Running running = new Running("23 Dec 2026", 45, 6);
        Cycling cycling = new Cycling("7 Oct 2027", 60, 20);
        Swimming swimming = new Swimming("6 Jun 2027", 30, 90);
        
        List<Activity> activities = new List<Activity>{running, swimming, cycling};

        foreach (Activity activity in activities)
        {
            Console.WriteLine(activity.GetSummary());
        }
    }
}