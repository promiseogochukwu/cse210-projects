
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

public class GoalManager
{
    private List<Goal> _goals;
    private int _score;

    public GoalManager()
    {
        _goals = new List<Goal>();
        _score = 0;
    }

    public void DisplayScore()
    {
        int level = (_score / 500) + 1;

        Console.WriteLine("\n========== YOUR PROGRESS ==========");
        Console.WriteLine($"Total Points: {_score}");
        Console.WriteLine($"Eternal Quest Level: {level}");

        if (level >= 5)
        {
            Console.WriteLine("Achievement: Eternal Champion!");
        }
        else if (level >= 3)
        {
            Console.WriteLine("Achievement: Dedicated Goal Seeker!");
        }
        else
        {
            Console.WriteLine("Keep going! Every step counts.");
        }

        Console.WriteLine("===================================");
    }

    public void DisplayGoals()
    {
        Console.WriteLine("\n========== YOUR GOALS ==========");

        if (_goals.Count == 0)
        {
            Console.WriteLine("You have not created any goals yet.");
            return;
        }

        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine(
                $"{i + 1}. {_goals[i].GetDetailsString()}");
        }

        Console.WriteLine("================================");
    }

    public void CreateGoal()
    {
        Console.WriteLine("\nWhat type of goal would you like to create?");
        Console.WriteLine("1. Simple Goal");
        Console.WriteLine("2. Eternal Goal");
        Console.WriteLine("3. Checklist Goal");

        int choice = ReadInt("Choose an option: ", 1, 3);

        string name = ReadText("Enter the goal name: ");
        string description = ReadText("Enter the goal description: ");

        int points = ReadInt(
            "How many points is this goal worth? ", 1, int.MaxValue);

        if (choice == 1)
        {
            _goals.Add(new SimpleGoal(name, description, points));
        }
        else if (choice == 2)
        {
            _goals.Add(new EternalGoal(name, description, points));
        }
        else
        {
            int requiredCount = ReadInt(
                "How many times must you complete this goal? ",
                1,
                int.MaxValue);

            int bonus = ReadInt(
                "How many bonus points will you receive? ",
                0,
                int.MaxValue);

            _goals.Add(new ChecklistGoal(
                name,
                description,
                points,
                requiredCount,
                bonus));
        }

        Console.WriteLine("\nYour new goal has been created successfully!");
    }

    public void RecordEvent()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("\nYou have no goals to record.");
            return;
        }

        DisplayGoals();

        int choice = ReadInt(
            "\nWhich goal did you accomplish? ",
            1,
            _goals.Count);

        Goal selectedGoal = _goals[choice - 1];

        if (selectedGoal.IsComplete())
        {
            Console.WriteLine("\nThis goal has already been completed.");
            return;
        }

        bool wasComplete = selectedGoal.IsComplete();

        int earnedPoints = selectedGoal.RecordEvent();

        _score += earnedPoints;

        Console.WriteLine(
            $"\nCongratulations! You earned {earnedPoints} points.");

        if (!wasComplete &&
            selectedGoal is ChecklistGoal checklistGoal &&
            checklistGoal.IsComplete())
        {
            int bonus = checklistGoal.GetBonus();

            _score += bonus;

            Console.WriteLine("You have completed your checklist goal!");
            Console.WriteLine($"You earned an extra {bonus} bonus points!");
        }

        DisplayScore();
    }

    public void SaveGoals()
    {
        string filename = ReadText(
            "Enter the filename to save your progress: ");

        try
        {
            using (StreamWriter outputFile = new StreamWriter(filename))
            {
                outputFile.WriteLine($"EternalQuest|1|{_score}");

                foreach (Goal goal in _goals)
                {
                    string name = Convert.ToBase64String(
                        Encoding.UTF8.GetBytes(goal.GetName()));

                    string description = Convert.ToBase64String(
                        Encoding.UTF8.GetBytes(goal.GetDescription()));

                    string[] parts = goal.GetStringRepresentation().Split('|');

                    // Store text safely so separators in descriptions
                    // cannot damage the save file.
                    parts[1] = name;
                    parts[2] = description;

                    outputFile.WriteLine(string.Join("|", parts));
                }
            }

            Console.WriteLine("\nYour goals and progress were saved successfully!");
        }
        catch (IOException)
        {
            Console.WriteLine("\nUnable to save your file.");
        }
        catch (UnauthorizedAccessException)
        {
            Console.WriteLine("\nYou do not have permission to save here.");
        }
    }

    public void LoadGoals()
    {
        string filename = ReadText(
            "Enter the filename to load your progress: ");

        if (!File.Exists(filename))
        {
            Console.WriteLine("\nThe requested file does not exist.");
            return;
        }

        try
        {
            string[] lines = File.ReadAllLines(filename);

            if (lines.Length == 0)
            {
                Console.WriteLine("The save file is empty.");
                return;
            }

            string[] header = lines[0].Split('|');

            if (header.Length != 3 ||
                header[0] != "EternalQuest" ||
                header[1] != "1")
            {
                Console.WriteLine("This is not a valid Eternal Quest save file.");
                return;
            }

            int loadedScore = int.Parse(header[2]);

            if (loadedScore < 0)
            {
                Console.WriteLine("The saved score is invalid.");
                return;
            }

            List<Goal> loadedGoals = new List<Goal>();

            for (int i = 1; i < lines.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(lines[i]))
                {
                    continue;
                }

                string[] parts = lines[i].Split('|');

                string name = Encoding.UTF8.GetString(
                    Convert.FromBase64String(parts[1]));

                string description = Encoding.UTF8.GetString(
                    Convert.FromBase64String(parts[2]));

                int points = int.Parse(parts[3]);

                if (points < 1)
                {
                    throw new FormatException("Invalid goal points.");
                }

                if (parts[0] == "SimpleGoal" && parts.Length == 5)
                {
                    bool isComplete = bool.Parse(parts[4]);

                    loadedGoals.Add(new SimpleGoal(
                        name,
                        description,
                        points,
                        isComplete));
                }
                else if (parts[0] == "EternalGoal" && parts.Length == 4)
                {
                    loadedGoals.Add(new EternalGoal(
                        name,
                        description,
                        points));
                }
                else if (parts[0] == "ChecklistGoal" && parts.Length == 7)
                {
                    int requiredCount = int.Parse(parts[4]);
                    int completedCount = int.Parse(parts[5]);
                    int bonus = int.Parse(parts[6]);

                    loadedGoals.Add(new ChecklistGoal(
                        name,
                        description,
                        points,
                        requiredCount,
                        bonus,
                        completedCount));
                }
                else
                {
                    throw new FormatException("Invalid goal information.");
                }
            }

            // Replace existing information only after loading succeeds.
            _goals = loadedGoals;
            _score = loadedScore;

            Console.WriteLine("\nYour goals and progress were loaded successfully!");

            DisplayGoals();
            DisplayScore();
        }
        catch (Exception ex) when (
            ex is IOException ||
            ex is UnauthorizedAccessException ||
            ex is FormatException ||
            ex is IndexOutOfRangeException ||
            ex is ArgumentException ||
            ex is OverflowException)
        {
            Console.WriteLine(
                "\nUnable to load the file. Check that the save file is valid.");
        }
    }

    private string ReadText(string message)
    {
        while (true)
        {
            Console.Write(message);

            string input = Console.ReadLine() ?? "";

            if (!string.IsNullOrWhiteSpace(input))
            {
                return input.Trim();
            }

            Console.WriteLine("Please enter a value.");
        }
    }

    private int ReadInt(string message, int minimum, int maximum)
    {
        while (true)
        {
            Console.Write(message);

            string input = Console.ReadLine() ?? "";

            if (int.TryParse(input, out int number) &&
                number >= minimum &&
                number <= maximum)
            {
                return number;
            }

            Console.WriteLine("Please enter a valid number.");
        }
    }
}
