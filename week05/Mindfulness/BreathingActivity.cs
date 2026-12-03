
using System;

public class BreathingActivity : Activity
{
    private const string Description =
        "This activity will help you relax by walking you through " +
        "breathing in and out slowly. Clear your mind and focus on your breathing.";

    public BreathingActivity()
        : base("Breathing Activity", Description)
    {
    }

    public override void Run()
    {
        StartActivity();

        DateTime endTime = DateTime.Now.AddSeconds(Duration);

        while (DateTime.Now < endTime)
        {
            Console.WriteLine();
            Console.Write("Breathe in... ");
            ShowCountDown(4);

            if (DateTime.Now >= endTime)
            {
                break;
            }

            Console.WriteLine();
            Console.Write("Breathe out... ");
            ShowCountDown(4);
        }

        EndActivity();
    }
}
