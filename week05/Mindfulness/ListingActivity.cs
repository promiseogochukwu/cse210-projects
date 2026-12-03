
using System;
using System.Collections.Generic;

public class ListingActivity : Activity
{
    private const string Description =
        "This activity will help you reflect on the good things " +
        "in your life by having you list as many things as you can " +
        "in a certain area.";

    private List<string> _prompts;
    private HashSet<string> _usedPrompts;
    private List<string> _responses;

    public ListingActivity()
        : base("Listing Activity", Description)
    {
        _prompts = new List<string>
        {
            "Who are people that you appreciate?",
            "What are personal strengths of yours?",
            "Who are people that you have helped this week?",
            "When have you felt the Holy Ghost this month?",
            "Who are some of your personal heroes?",
            "What are things that make you happy?",
            "What are some blessings in your life?",
            "What are things you are grateful for?"
        };

        _usedPrompts = new HashSet<string>();
        _responses = new List<string>();
    }

    public override void Run()
    {
        StartActivity();

        _responses.Clear();

        string prompt = GetRandomUnusedPrompt(
            _prompts, _usedPrompts);

        Console.WriteLine();
        Console.WriteLine("List as many responses as you can to the following prompt:");
        Console.WriteLine();
        Console.WriteLine($"--- {prompt} ---");

        Console.WriteLine();
        Console.WriteLine("You may begin in:");
        ShowCountDown(5);

        Console.WriteLine();
        Console.WriteLine("Start listing your answers below.");
        Console.WriteLine("Press Enter after each answer.");
        Console.WriteLine();

        DateTime endTime = DateTime.Now.AddSeconds(Duration);

        while (DateTime.Now < endTime)
        {
            Console.Write("> ");

            string answer = Console.ReadLine();

            if (DateTime.Now >= endTime)
            {
                break;
            }

            if (!string.IsNullOrWhiteSpace(answer))
            {
                _responses.Add(answer.Trim());
            }
        }

        Console.WriteLine();
        Console.WriteLine("You listed " + _responses.Count + " items!");

        Console.WriteLine();
        Console.WriteLine("Here are your responses:");

        foreach (string response in _responses)
        {
            Console.WriteLine("- " + response);
        }

        EndActivity();
    }
}
