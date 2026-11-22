using System;
using System.Net;

class Program// In this program what I did to go above and beyond was in the place where the 
//              "X" went to mark completion of the goal I had each goal type have a diffrent thing there to indicate its progress.
{
    static void Main(string[] args)
    {
        
        Menu menu = new Menu();
        Goals goals = new Goals();

        int response = 0;
        while (response != 6)
        {
            Console.Clear();
            Console.WriteLine($" total points:  {goals.GetTotalPoints()} points");
            response = menu.MainMenu();

            switch (response)
            {
                case 1://new goal
                    Console.Clear();
                    int type = menu.SubMenu();
                    switch (type)
                    {
                        case 1://simple
                        SimpleGoal goalSimple = new SimpleGoal();
                        goals.AddGoal(goalSimple);
                        break;
                        case 2://eternal
                        EternalGoal goalEternal = new EternalGoal();
                        goals.AddGoal(goalEternal);
                        break;
                        case 3://CheckList
                        CheckListGoal goalCheck = new CheckListGoal();
                        goals.AddGoal(goalCheck);
                        break;
                    }
                break;
                case 2://List goals
                goals.DisplayGoals();
                Console.Write("Press enter to continue");
                Console.ReadLine();
                break;
                case 3://save goals
                goals.SaveToFile();
                break;
                case 4://load goals
                goals.LoadFromFile();
                break;
                case 5://record event
                goals.RecordEvent();
                break;
            }
        }
        

        
    }
}