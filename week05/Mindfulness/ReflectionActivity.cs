
using System;
using System.Collections.Generic;

public class ReflectionActivity : Activity
{
    private const string Description =
        "This activity will help you reflect on times in your life " +
        "when you have shown strength and resilience. This will help " +
        "you recognize the power you have and how you can use it " +
        "in other aspects of your life.";

    private List<string> _prompts;
    private List<string> _questions;

    private HashSet<string> _usedPrompts;
    private HashSet<string> _usedQuestions;

    public ReflectionActivity()
        : base("Reflection Activity", Description)
    {
        _prompts = new List<string>
        {
            "Think of a time when you stood up for someone else.",
            "Think of a time when you did something really difficult.",
            "Think of a time when you helped someone in need.",
            "Think of a time when you did something truly selfless.",
            "Think of a time when you overcame a personal challenge.",
            "Think of a time when you made someone happy."
        };

        _questions = new List<string>
        {
            "Why was this experience meaningful to you?",
            "Have you ever done anything like this before?",
            "How did you get started?",
            "How did you feel when it was complete?",
            "What made this time different from other times?",
            "What is your favorite thing about this experience?",
            "What could you learn from this experience?",
            "What did you learn about yourself?",
            "How can you keep this experience in mind in the future?"
        };

        _usedPrompts = new HashSet<string>();
        _usedQuestions = new HashSet<string>();
    }

    public override void Run()
    {
        StartActivity();

        DateTime endTime = DateTime.Now.AddSeconds(Duration);

        string prompt = GetRandomUnusedPrompt(
            _prompts, _usedPrompts);

        Console.WriteLine();
        Console.WriteLine("Consider the following prompt:");
        Console.WriteLine();
        Console.WriteLine($"--- {prompt} ---");

        Console.WriteLine();
        Console.WriteLine("When you have something in mind, press Enter to continue.");
        Console.ReadLine();

        Console.WriteLine();
        Console.WriteLine("Now reflect on the following questions:");

        while (DateTime.Now < endTime)
        {
            string question = GetRandomUnusedPrompt(
                _questions, _usedQuestions);

            Console.WriteLine();
            Console.WriteLine(question);

            ShowSpinner(5);
        }

        EndActivity();
    }
}
