using System.Text;

namespace YouTubeVideos;

public class Video
{
    private readonly string _title;
    private readonly string _author;
    private readonly int _lengthInSeconds;
    private readonly List<Comment> _comments;

    public Video(string title, string author, int lengthInSeconds)
    {
        if (lengthInSeconds < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(lengthInSeconds));
        }

        _title = title;
        _author = author;
        _lengthInSeconds = lengthInSeconds;
        _comments = new List<Comment>();
    }

    public void AddComment(Comment comment)
    {
        _comments.Add(comment);
    }

    public int GetCommentCount()
    {
        return _comments.Count;
    }

    public string GetDisplayText()
    {
        StringBuilder display = new StringBuilder();
        display.AppendLine($"Title: {_title}");
        display.AppendLine($"Author: {_author}");
        display.AppendLine($"Length: {_lengthInSeconds} seconds");
        display.AppendLine($"Comments: {GetCommentCount()}");
        display.AppendLine("Comment list:");

        foreach (Comment comment in _comments)
        {
            display.AppendLine($"- {comment.GetDisplayText()}");
        }

        return display.ToString().TrimEnd();
    }
}
