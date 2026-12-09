using System;

// Eternal Quest: track goals and earn points for working on them.
//
// EXCEEDING REQUIREMENTS:
// 1. Levels: every 1000 points raises the player one level, and each
//    level has a title (Novice Quester, Apprentice, Faithful Traveler...).
//    The current level and the points needed for the next one show above
//    the menu, and a LEVEL UP message appears when a new level is reached.
// 2. Negative goals: a fourth goal type for bad habits. Recording one
//    subtracts points and counts how many times the player slipped.
// 3. Input checks: number questions keep asking until a valid whole
//    number is typed, and invalid menu or goal choices show a message
//    instead of crashing. Recording a finished simple or checklist goal
//    again gives no extra points.
// 4. Goal descriptions may contain commas, because the save file
//    separates fields with "|".

class Program
{
    static void Main(string[] args)
    {
        GoalManager manager = new GoalManager();
        manager.Start();
    }
}
