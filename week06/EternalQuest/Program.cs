
using System;

class Program
{
    static void Main(string[] args)
    {
        /*
         * CREATIVITY AND EXCEEDING REQUIREMENTS:
         *
         * I added an Eternal Quest leveling system.
         * Users gain a new level for every 500 points earned.
         * I also included achievement messages to encourage
         * users to continue working towards their goals.
         *
         * The program also validates user input and safely
         * saves goal names and descriptions.
         */

        GoalManager manager = new GoalManager();

        bool running = true;

        Console.WriteLine("======================================");
        Console.WriteLine("          WELCOME TO ETERNAL QUEST    ");
        Console.WriteLine("======================================");
        Console.WriteLine("Build good habits. Reach your goals.");
        Console.WriteLine("Earn points and level up!");

        while (running)
        {
            Console.WriteLine("\n========== MAIN MENU ==========");
            Console.WriteLine("1. Create New Goal");
            Console.WriteLine("2. List Goals");
            Console.WriteLine("3. Record Goal Event");
            Console.WriteLine("4. Display Score");
            Console.WriteLine("5. Save Goals");
            Console.WriteLine("6. Load Goals");
            Console.WriteLine("7. Quit");
            Console.WriteLine("===============================");

            Console.Write("Select an option: ");

            string choice = Console.ReadLine() ?? "";

            switch (choice)
            {
                case "1":
                    manager.CreateGoal();
                    break;

                case "2":
                    manager.DisplayGoals();
                    break;

                case "3":
                    manager.RecordEvent();
                    break;

                case "4":
                    manager.DisplayScore();
                    break;

                case "5":
                    manager.SaveGoals();
                    break;

                case "6":
                    manager.LoadGoals();
                    break;

                case "7":
                    running = false;

                    Console.WriteLine("\nThank you for using Eternal Quest!");
                    Console.WriteLine("Keep working towards your goals.");
                    break;

                default:
                    Console.WriteLine(
                        "\nInvalid option. Please select from 1 to 7.");
                    break;
            }
        }
    }
}
