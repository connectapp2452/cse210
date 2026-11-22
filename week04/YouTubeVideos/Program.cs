using YouTubeVideos;

class Program
{
    static void Main(string[] args)
    {
        List<Video> videos = new List<Video>
        {
            new Video("How to Make Perfect Pancakes", "Kitchen with Maya", 485),
            new Video("C# Classes in 10 Minutes", "Code with Jordan", 612),
            new Video("A Walk Through Lagos", "Everyday Explorer", 754)
        };

        videos[0].AddComment(new Comment("Daniel", "The pancakes came out fluffy!"));
        videos[0].AddComment(new Comment("Grace", "I added bananas and they were delicious."));
        videos[0].AddComment(new Comment("Musa", "Thanks for explaining each step."));

        videos[1].AddComment(new Comment("Amina", "The class example finally makes sense."));
        videos[1].AddComment(new Comment("Leo", "Could you make a video about constructors next?"));
        videos[1].AddComment(new Comment("Chika", "Clear and helpful explanation."));

        videos[2].AddComment(new Comment("Tobi", "I recognized that street near Ajah."));
        videos[2].AddComment(new Comment("Zara", "The market looked amazing."));
        videos[2].AddComment(new Comment("Emeka", "Please make another Lagos video."));

        foreach (Video video in videos)
        {
            Console.WriteLine(video.GetDisplayText());
            Console.WriteLine(new string('-', 50));
        }
    }
}
