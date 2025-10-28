using System;

namespace CommandCenter_Part1
{
    class Program
    {
        static void Main(string[] args)
        {
            string userName = "Guest";
            bool isOperational = true;
            int commandsProcessed = 0;

            Console.WriteLine("=== Welcome to the Command Center ===");
            Console.WriteLine("Type 'help' to see available commands.\n");

            while (isOperational)
            {
                Console.Write("Enter command: ");
                string command = Console.ReadLine()?.Trim().ToLower();
                commandsProcessed++;

                if (command == "help")
                {
                    ShowHelp();
                }
                else if (command == "set_name")
                {
                    userName = SetUserName();
                }
                else if (command == "status")
                {
                    ShowStatus(userName, isOperational, commandsProcessed);
                }
                else if (command == "exit")
                {
                    Console.WriteLine($"Goodbye, {userName}!");
                    isOperational = false;
                }
                else
                {
                    Console.WriteLine("Invalid command. Try again.");
                }
            }
        }

        static void ShowHelp()
        {
            Console.WriteLine("\nAvailable commands:");
            Console.WriteLine(" help      - Show list of available commands");
            Console.WriteLine(" set_name  - Change your user name");
            Console.WriteLine(" status    - Show current system status");
            Console.WriteLine(" exit      - Close the program\n");
        }

        static string SetUserName()
        {
            Console.Write("Enter your new name: ");
            string newName = Console.ReadLine();
            Console.WriteLine($"Name updated! Welcome, {newName}.\n");
            return newName;
        }

        static void ShowStatus(string userName, bool isOperational, int commandsProcessed)
        {
            Console.WriteLine("\n=== System Status ===");
            Console.WriteLine($"User Name: {userName}");
            Console.WriteLine($"Operational: {isOperational}");
            Console.WriteLine($"Commands Processed: {commandsProcessed}");
        }
    }
}
