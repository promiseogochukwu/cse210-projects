
using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        bool running = true;

        int totalActivitiesCompleted = 0;
        int totalMindfulnessSeconds = 0;

        List<string> activityHistory = new List<string>();

        while (running)
        {
            Console.Clear();

            Console.WriteLine("====================================");
            Console.WriteLine("       MINDFULNESS PROGRAM");
            Console.WriteLine("====================================");
            Console.WriteLine();
            Console.WriteLine("Menu Options:");
            Console.WriteLine();
            Console.WriteLine("1. Start Breathing Activity");
            Console.WriteLine("2. Start Reflection Activity");
            Console.WriteLine("3. Start Listing Activity");
            Console.WriteLine("4. View Activity Statistics");
            Console.WriteLine("5. View Activity History");
            Console.WriteLine("6. Quit");
            Console.WriteLine();

            Console.Write("Select a choice from the menu: ");

            string choice = Console.ReadLine();

            Activity activity = null;

            switch (choice)
            {
                case "1":
                    activity = new BreathingActivity();
                    break;

                case "2":
                    activity = new ReflectionActivity();
                    break;

                case "3":
                    activity = new ListingActivity();
                    break;

                case "4":
                    DisplayStatistics(
                        totalActivitiesCompleted,
                        totalMindfulnessSeconds);
                    break;

                case "5":
                    DisplayHistory(activityHistory);
                    break;

                case "6":
                    running = false;
                    Console.WriteLine();
                    Console.WriteLine("Thank you for using the Mindfulness Program!");
                    Console.WriteLine("Remember to take time for yourself every day.");
                    break;

                default:
                    Console.WriteLine();
                    Console.WriteLine("Invalid choice. Please select 1 to 6.");
                    Console.WriteLine("Press Enter to continue.");
                    Console.ReadLine();
                    break;
            }

            if (activity != null)
            {
                activity.Run();

                // EXTRA FEATURES:
                // 1. Tracks the total number of completed activities.
                // 2. Calculates the total time spent on mindfulness.
                // 3. Keeps a history of completed activities.
                // 4. Uses random prompts and questions without repetition
                //    until all available options have been used.
                // 5. Includes input validation and countdown animations.

                totalActivitiesCompleted++;
                totalMindfulnessSeconds += activity.Duration;

                string historyEntry =
                    activity.Name + " - " +
                    activity.Duration + " seconds";

                activityHistory.Add(historyEntry);

                Console.WriteLine();
                Console.WriteLine("Press Enter to return to the main menu.");
                Console.ReadLine();
            }
        }
    }

    static void DisplayStatistics(int totalActivities, int totalSeconds)
    {
        Console.Clear();

        Console.WriteLine("====================================");
        Console.WriteLine("       ACTIVITY STATISTICS");
        Console.WriteLine("====================================");
        Console.WriteLine();

        Console.WriteLine("Activities completed: " + totalActivities);
        Console.WriteLine("Total mindfulness time: " + totalSeconds + " seconds");

        int minutes = totalSeconds / 60;
        int seconds = totalSeconds % 60;

        Console.WriteLine(
            "Total time in minutes: " + minutes +
            " minutes and " + seconds + " seconds");

        Console.WriteLine();
        Console.WriteLine("Keep making time for your well-being!");
        Console.WriteLine();
        Console.WriteLine("Press Enter to return to the menu.");
        Console.ReadLine();
    }

    static void DisplayHistory(List<string> history)
    {
        Console.Clear();

        Console.WriteLine("====================================");
        Console.WriteLine("        ACTIVITY HISTORY");
        Console.WriteLine("====================================");
        Console.WriteLine();

        if (history.Count == 0)
        {
            Console.WriteLine("No activities have been completed yet.");
        }
        else
        {
            for (int i = 0; i < history.Count; i++)
            {
                Console.WriteLine((i + 1) + ". " + history[i]);
            }
        }

        Console.WriteLine();
        Console.WriteLine("Press Enter to return to the menu.");
        Console.ReadLine();
    }
}
