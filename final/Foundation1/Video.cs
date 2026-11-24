public class Video
{
    private string _title;
    private string _author;
    private int _length;
    private List<Comment> _comments = new List<Comment>();

    public Video(string title, string author, int length, List<Comment> comments)
    {
        _title = title;
        _author = author;
        _length = length;
        _comments = comments;
    }

    public int GetCommentNumber()
    {
        return _comments.Count;
    }

    // public void MakeCommentList(List<string> comments)
    // {
    //     foreach (string comment in comments)
    //     {
    //         string[] parts = comment.Split(":");
    //         Comment newComment = new Comment(parts[0],parts[1]);
    //         _comments.Add(newComment);
    //     }
    // }

    public void Display()
    {
        Console.WriteLine($"{_title}  {_length}(seconds)");
        Console.WriteLine(_author);
        Console.WriteLine();
        Console.WriteLine($"Comments({GetCommentNumber()}):");
        foreach (Comment comment in _comments)
        {
            comment.DisplayComment();
        }
    }
}