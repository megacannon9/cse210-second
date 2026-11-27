using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Welcome to your Eternal Quest!");
        GoalManager manager = new GoalManager();
        manager.Start();
    }
}