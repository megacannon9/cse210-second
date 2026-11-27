using System;
using System.Collections.Generic;
using System.IO;

public class GoalManager
{
    // The manager works with the base type Goal only; it never needs to
    // know which concrete kind of goal it is holding (polymorphism).
    private List<Goal> _goals = new List<Goal>();
    private int _score = 0;

    // A little extra gamification flavor (optional — remove if you like).
    private static readonly string[] _ranks =
    {
        "Fuzzy Rookie", "Courageous Cub", "Brave Explorer", "Goal Getter",
        "Achievement All-Star", "Purposeful Champion", "Eternal Legend",
        "Ninja Unicorn"
    };

    public void Start()
    {
        while (true)
        {
            DisplayPlayerInfo();
            Console.WriteLine();
            Console.WriteLine("Menu Options:");
            Console.WriteLine("  1. Create New Goal");
            Console.WriteLine("  2. List Goals");
            Console.WriteLine("  3. Save Goals");
            Console.WriteLine("  4. Load Goals");
            Console.WriteLine("  5. Record Event");
            Console.WriteLine("  6. Quit");
            Console.Write("Select a choice from the menu: ");

            string choice = Console.ReadLine();
            Console.WriteLine();

            switch (choice)
            {
                case "1": CreateGoal(); break;
                case "2": ListGoalDetails(); break;
                case "3": SaveGoals(); break;
                case "4": LoadGoals(); break;
                case "5": RecordGoalEvent(); break;
                case "6": return;
                default: Console.WriteLine("Please choose a number from 1 to 6."); break;
            }
        }
    }

    public void DisplayPlayerInfo()
    {
        Console.WriteLine($"You have {_score} points.");
        int level = _score / 1000 + 1;
        string rank = _ranks[Math.Min(level - 1, _ranks.Length - 1)];
        Console.WriteLine($"You are a Level {level} {rank}.");
    }

    public void ListGoalDetails()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("You have no goals yet. Create one first!");
            return;
        }

        Console.WriteLine("The goals are:");
        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetDetailsString()}");
        }
    }

    public void CreateGoal()
    {
        Console.WriteLine("The types of goals are:");
        Console.WriteLine("  1. Simple Goal");
        Console.WriteLine("  2. Eternal Goal");
        Console.WriteLine("  3. Checklist Goal");
        Console.Write("Which type of goal would you like to create? ");
        string type = Console.ReadLine();

        Console.Write("What is the name of your goal? ");
        string name = Console.ReadLine();
        Console.Write("What is a short description of it? ");
        string description = Console.ReadLine();
        int points = ReadInt("What is the amount of points associated with this goal? ");

        switch (type)
        {
            case "1":
                _goals.Add(new SimpleGoal(name, description, points));
                break;
            case "2":
                _goals.Add(new EternalGoal(name, description, points));
                break;
            case "3":
                int target = ReadInt("How many times does this goal need to be accomplished for a bonus? ");
                int bonus = ReadInt("What is the bonus for accomplishing it that many times? ");
                _goals.Add(new ChecklistGoal(name, description, points, target, bonus));
                break;
            default:
                Console.WriteLine("Unknown goal type. No goal created.");
                break;
        }
    }

    public void RecordGoalEvent()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("You have no goals yet. Create one first!");
            return;
        }

        Console.WriteLine("The goals are:");
        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetShortName()}");
        }
        Console.Write("Which goal did you accomplish? ");

        if (!int.TryParse(Console.ReadLine(), out int index) || index < 1 || index > _goals.Count)
        {
            Console.WriteLine("That was not a valid goal number.");
            return;
        }

        Goal goal = _goals[index - 1];
        int earned = goal.RecordEvent(); // Polymorphism: the correct override runs.

        if (earned > 0)
        {
            _score += earned;
            Console.WriteLine();
            Console.WriteLine($"Congratulations! You earned {earned} points!");
            Console.WriteLine($"You now have {_score} points.");
        }
        else
        {
            Console.WriteLine("That goal is already complete. Great job finishing it!");
        }
    }

    public void SaveGoals()
    {
        Console.Write("What is the filename for the goal file? ");
        string filename = Console.ReadLine();

        using (StreamWriter output = new StreamWriter(filename))
        {
            output.WriteLine(_score); // First line is the score.
            foreach (Goal goal in _goals)
            {
                // Polymorphism: each goal knows how to represent itself.
                output.WriteLine(goal.GetStringRepresentation());
            }
        }

        Console.WriteLine("Your goals and score have been saved.");
    }

    public void LoadGoals()
    {
        Console.Write("What is the filename for the goal file? ");
        string filename = Console.ReadLine();

        if (!File.Exists(filename))
        {
            Console.WriteLine("Sorry, I couldn't find that file.");
            return;
        }

        string[] lines = File.ReadAllLines(filename);
        _goals.Clear();
        _score = int.Parse(lines[0]);

        for (int i = 1; i < lines.Length; i++)
        {
            if (string.IsNullOrWhiteSpace(lines[i]))
            {
                continue;
            }

            string[] parts = lines[i].Split('|');
            string name = parts[1];
            string description = parts[2];
            int points = int.Parse(parts[3]);

            switch (parts[0])
            {
                case "SimpleGoal":
                    _goals.Add(new SimpleGoal(name, description, points, bool.Parse(parts[4])));
                    break;
                case "EternalGoal":
                    _goals.Add(new EternalGoal(name, description, points));
                    break;
                case "ChecklistGoal":
                    int bonus = int.Parse(parts[4]);
                    int target = int.Parse(parts[5]);
                    int completed = int.Parse(parts[6]);
                    _goals.Add(new ChecklistGoal(name, description, points, target, bonus, completed));
                    break;
            }
        }

        Console.WriteLine("Your goals and score have been loaded.");
    }

    private static int ReadInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine(), out int value) && value >= 0)
            {
                return value;
            }
            Console.WriteLine("Please enter a non-negative whole number.");
        }
    }
}