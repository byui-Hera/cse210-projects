using System;

namespace YoutubeVideos;

class AbstractionProgram
{
    public void Main()
    {
        List<Video> videos = new List<Video>();

        Video v1 = new Video("Morning Desk Setup Tour", "TechWithMaya", 420);
        v1.AddComment(new Comment("JordanLee", "Clean setup! What monitor arm is that?"));
        v1.AddComment(new Comment("SamirK", "Love the warm lighting."));
        v1.AddComment(new Comment("ElenaR", "Subbed for more desk ideas."));
        videos.Add(v1);

        Video v2 = new Video("10-Minute Healthy Stir Fry", "QuickKitchen", 615);
        v2.AddComment(new Comment("ChefToby", "High heat at the end makes a big difference."));
        v2.AddComment(new Comment("PriyaN", "Made this for dinner tonight—so fast!"));
        v2.AddComment(new Comment("AlexM", "Can you use tofu instead of chicken?"));
        videos.Add(v2);

        Video v3 = new Video("Hiking Angels Landing Tips", "TrailNotes", 540);
        v3.AddComment(new Comment("HannahB", "Start early to beat the crowds."));
        v3.AddComment(new Comment("CarlosD", "Good reminder about bringing enough water."));
        v3.AddComment(new Comment("DevonP", "Those views never get old."));
        videos.Add(v3);

        foreach (Video video in videos)
        {
            video.Display();
        }
    }
}


public class Comment
{
    public string Author { get; set; }
    public string Text { get; set; }

    public Comment(string author, string text)
    {
        Author = author;
        Text = text;
    }
}


public class Video
{
    public string Title { get; set; }
    public string Author { get; set; }
    public int LengthSeconds { get; set; }
    public List<Comment> Comments { get; set; }


    public Video(string title, string author, int lengthSeconds)
    {
        Title = title;
        Author = author;
        LengthSeconds = lengthSeconds;
        Comments = new List<Comment>();
    }


    public void AddComment(Comment comment)
    {
        Comments.Add(comment);
    }


    public int GetCommentCount()
    {
        return Comments.Count;
    }



    public void Display()
    {
        Console.WriteLine($"Title: {Title}");
        Console.WriteLine($"Author: {Author}");
        Console.WriteLine($"Length: {LengthSeconds}");
        Console.WriteLine($"Comments {GetCommentCount()}");


        foreach (Comment comment in Comments)
        {
            Console.WriteLine($" - {comment.Author}: {comment.Text}");
        }
        Console.WriteLine();
    }
}

