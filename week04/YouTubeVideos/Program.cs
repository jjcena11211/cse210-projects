using System;

class Program
{
    static void Main(string[] args)
    {
        List<Video> videos = new List<Video>();

        Video video1 = new Video("Unboxing the New AeroBlend Blender", "KitchenWithKara", 645);
        video1.AddComment(new Comment("Mike R.", "That blender looks super powerful!"));
        video1.AddComment(new Comment("Sarah L.", "Where can I buy one of these?"));
        video1.AddComment(new Comment("Tom B.", "Great review, very honest."));
        videos.Add(video1);

        Video video2 = new Video("Top 5 Running Shoes of the Year", "FitFeet", 812);
        video2.AddComment(new Comment("Jenna P.", "I love the StrideMax pair you showed."));
        video2.AddComment(new Comment("Carlos D.", "Can you do a trail shoe version next?"));
        video2.AddComment(new Comment("Aisha K.", "Bought #2 because of this video!"));
        video2.AddComment(new Comment("Ben W.", "Super helpful comparison."));
        videos.Add(video2);

        Video video3 = new Video("Morning Routine with SunUp Coffee", "DailyDan", 420);
        video3.AddComment(new Comment("Lily M.", "That coffee mug is so cute."));
        video3.AddComment(new Comment("Ethan S.", "I need to try SunUp Coffee now."));
        video3.AddComment(new Comment("Grace H.", "Your routine is so relaxing to watch."));
        videos.Add(video3);

        Video video4 = new Video("Gaming Setup Tour 2026", "PixelPete", 1035);
        video4.AddComment(new Comment("Noah T.", "What keyboard is that?"));
        video4.AddComment(new Comment("Olivia F.", "The lighting is amazing!"));
        video4.AddComment(new Comment("Ryan G.", "Clean setup, love the monitor arm."));
        videos.Add(video4);

        foreach (Video video in videos)
        {
            video.Display();
            Console.WriteLine();
        }
    }
}
