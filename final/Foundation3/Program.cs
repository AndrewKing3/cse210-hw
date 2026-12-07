using System;

class Program
{
    static void Main(string[] args)
    {

        Address lectureAddress = new Address("3011 confusedPath", "Lost City", "Why?-oming", "USA" );
        Lecture lecture = new Lecture("Feeling Lost", "this is a lecture on what to do when you feel lost", "Feb 29", "12:68", lectureAddress, "Tyler", 36);

        Address receptionAddress = new Address("1225 ChritmasDrive", "New York City", "NewYork", "USA");
        Reception reception = new Reception("Very cool reception", "to be honest, I have no idea what a reception is", "Dec 23", "5:00 pm", receptionAddress, "rsvpsEmail31@Gmail.com");

        Address OutdoorAddress = new Address("43110 AshenRoad", "Crestwood", "Kentucky", "USA");
        Outdoor outdoor = new Outdoor("Tonys 50th Birthday", "we are going to be celerbration the 50th birthday of Tony", "Jan 26", "6:30 pm", OutdoorAddress, "Sunny");


        List<Event> events = new List<Event>{lecture, reception, outdoor};

        foreach (Event thing in events)
        {
            Console.WriteLine($"{thing.GetStandardDetails()}\n");
            Console.WriteLine($"{thing.GetFullInfo()}\n");
            Console.WriteLine($"{thing.Short()}\n");
        } 

        
    }
}