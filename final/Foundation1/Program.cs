using System;

class Program
{
    static void Main(string[] args)
    {
        List<Comment> comments1 = new List<Comment>{new Comment("Brad", "first"), new Comment("Olivia","Hello!"), new Comment("Marcus", "I watched the video"), new Comment("Sohpia","How do I leave a comment?")};
        List<Comment> comments2 = new List<Comment>{new Comment("Brad", "first"), new Comment("Abigail", "Thanks! this helped"), new Comment("Liam", "I already knew this"), new Comment("Henry", "@Laim Why did you watch then?")};
        List<Comment> comments3 = new List<Comment>{new Comment("David", "Ph 220 is not easy."), new Comment("Brad", "Second"), new Comment("Harper","Glad you found it easy"), new Comment("Colson", "You might be right")};
        List<Comment> comments4 = new List<Comment>{new Comment("Brad", "first"), new Comment("Olivia", "@Brad second video I've seen you comment this"), new Comment("George","Finally finished all my projects with this")};

        Video video1 = new Video("YouTube Video", "Ethan", 255, comments1);
        Video video2 = new Video("How to Code in C# Part 1", "Gary", 1005, comments2);
        Video video3 = new Video("PH 220 is actually not too bad", "Bella", 2026, comments3);
        Video video4 = new Video("How to complete any project in an hour", "Vance", 3600, comments4);

        List<Video> videos = new List<Video>{video1, video2, video3, video4};

        foreach (Video video in videos)
        {
            video.Display();
            Console.WriteLine("____________________________________");
        }


    }
}