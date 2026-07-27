using System;

namespace HelloDocker
{
    class Program
    {
        static void Main(string[] args)
        {
            ShowWelcome();

            string name = Ask("Enter your name");
            string learning = Ask("What are you learning right now");
            string favoriteTech = Ask("What is your favorite programming language or tool");
            string goal = Ask("What would you like to build with Docker and C#");

            Console.WriteLine();
            Console.WriteLine("==================================");
            Console.WriteLine("Introduction Summary");
            Console.WriteLine("==================================");
            Console.WriteLine($"Name: {name}");
            Console.WriteLine($"Learning: {learning}");
            Console.WriteLine($"Favorite tech: {favoriteTech}");
            Console.WriteLine($"Goal: {goal}");
            Console.WriteLine();
            Console.WriteLine("Great job! This simple C# introduction app helps you practice console input and output.");
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey(true);
        }

        static void ShowWelcome()
        {
            Console.WriteLine("==================================");
            Console.WriteLine("Hello C# Introduction App");
            Console.WriteLine("Welcome to Docker + C# learning");
            Console.WriteLine("==================================");
            Console.WriteLine();
        }

        static string Ask(string prompt)
        {
            Console.Write($"{prompt}: ");
            string? response = Console.ReadLine();
            return string.IsNullOrWhiteSpace(response) ? "N/A" : response.Trim();
        }
    }
}
