using System;
using System.Collections.Generic;

// W05 Project: Mindfulness Program
//
// Exceeding requirements:
// 1. Prompts and questions never repeat until every one in the list has been
//    used in this session (see RandomPicker.cs).
// 2. The program keeps a session log of how many times each activity was
//    completed and shows it when the user quits.
// 3. The duration input is validated, so typing something that is not a
//    positive whole number asks again instead of crashing.

class Program
{
    static void Main(string[] args)
    {
        BreathingActivity breathing = new BreathingActivity();
        ReflectingActivity reflecting = new ReflectingActivity();
        ListingActivity listing = new ListingActivity();

        Dictionary<string, int> log = new Dictionary<string, int>
        {
            { breathing.GetName(), 0 },
            { reflecting.GetName(), 0 },
            { listing.GetName(), 0 }
        };

        bool running = true;

        while (running)
        {
            if (!Console.IsOutputRedirected) Console.Clear();
            Console.WriteLine("Menu Options:");
            Console.WriteLine("  1. Start breathing activity");
            Console.WriteLine("  2. Start reflecting activity");
            Console.WriteLine("  3. Start listing activity");
            Console.WriteLine("  4. Quit");
            Console.Write("Select a choice from the menu: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    breathing.Run();
                    log[breathing.GetName()]++;
                    break;
                case "2":
                    reflecting.Run();
                    log[reflecting.GetName()]++;
                    break;
                case "3":
                    listing.Run();
                    log[listing.GetName()]++;
                    break;
                case "4":
                case null:
                    running = false;
                    break;
                default:
                    Console.WriteLine("That is not a valid choice.");
                    System.Threading.Thread.Sleep(1500);
                    break;
            }
        }

        Console.WriteLine();
        Console.WriteLine("Activities completed this session:");
        foreach (KeyValuePair<string, int> entry in log)
        {
            Console.WriteLine($"  {entry.Key}: {entry.Value}");
        }
        Console.WriteLine("Goodbye!");
    }
}
