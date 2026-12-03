
using System;
using System.Collections.Generic;
using System.Threading;

public abstract class Activity
{
    private string _name;
    private string _description;
    private int _duration;

    private static readonly Random _random = new Random();

    public string Name
    {
        get { return _name; }
    }

    public int Duration
    {
        get { return _duration; }
    }

    public Activity(string name, string description)
    {
        _name = name;
        _description = description;
        _duration = 0;
    }

    public abstract void Run();

    protected void StartActivity()
    {
        Console.Clear();
        Console.WriteLine($"Welcome to the {_name}.");
        Console.WriteLine();
        Console.WriteLine(_description);
        Console.WriteLine();

        _duration = GetValidDuration();

        Console.WriteLine();
        Console.WriteLine("Get ready...");
        ShowSpinner(3);
    }

    protected void EndActivity()
    {
        Console.WriteLine();
        Console.WriteLine("Well done!");
        ShowSpinner(2);

        Console.WriteLine();
        Console.WriteLine($"You have completed the {_name}.");
        Console.WriteLine($"You spent {_duration} seconds on this activity.");

        ShowSpinner(3);
    }

    private int GetValidDuration()
    {
        while (true)
        {
            Console.Write("How long, in seconds, would you like for your session? ");

            string input = Console.ReadLine();

            if (int.TryParse(input, out int duration) && duration > 0)
            {
                return duration;
            }

            Console.WriteLine("Please enter a valid positive number.");
        }
    }

    protected void ShowSpinner(int seconds)
    {
        string[] animation = { "|", "/", "-", "\\" };

        DateTime endTime = DateTime.Now.AddSeconds(seconds);
        int index = 0;

        while (DateTime.Now < endTime)
        {
            Console.Write(animation[index % animation.Length]);
            Thread.Sleep(250);
            Console.Write("\b \b");
            index++;
        }
    }

    protected void ShowCountDown(int seconds)
    {
        for (int i = seconds; i > 0; i--)
        {
            Console.Write(i);
            Thread.Sleep(1000);
            Console.Write("\b \b");
        }
    }

    protected string GetRandomUnusedPrompt(
        List<string> prompts,
        HashSet<string> usedPrompts)
    {
        List<string> availablePrompts = new List<string>();

        foreach (string prompt in prompts)
        {
            if (!usedPrompts.Contains(prompt))
            {
                availablePrompts.Add(prompt);
            }
        }

        if (availablePrompts.Count == 0)
        {
            usedPrompts.Clear();
            availablePrompts.AddRange(prompts);
        }

        string selectedPrompt =
            availablePrompts[_random.Next(availablePrompts.Count)];

        usedPrompts.Add(selectedPrompt);

        return selectedPrompt;
    }
}
