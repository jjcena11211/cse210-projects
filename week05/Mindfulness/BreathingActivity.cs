using System;

public class BreathingActivity : Activity
{
    private int _breathInSeconds;
    private int _breathOutSeconds;

    public BreathingActivity()
        : base("Breathing Activity",
               "This activity will help you relax by walking you through breathing in and out slowly. " +
               "Clear your mind and focus on your breathing.")
    {
        _breathInSeconds = 4;
        _breathOutSeconds = 6;
    }

    public void Run()
    {
        DisplayStartingMessage();

        DateTime endTime = DateTime.Now.AddSeconds(GetDuration());

        while (DateTime.Now < endTime)
        {
            Console.WriteLine();
            Console.Write("Breathe in...");
            ShowCountDown(_breathInSeconds);

            Console.WriteLine();
            Console.Write("Now breathe out...");
            ShowCountDown(_breathOutSeconds);
            Console.WriteLine();
        }

        DisplayEndingMessage();
    }
}
