using System;

namespace MyConsoleApp 
{
    class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        /// <param name="args">Command-line arguments passed to the application.</param>
        static void Main(string[] args)
        {
            Console.WriteLine("Hello from GIT Course!");
            Console.WriteLine("This is a basic C# console application.");


            if (args.Length > 0)
            {
                Console.WriteLine($"You passed {args.Length} argument(s):");
                foreach (string arg in args)
                {
                    Console.WriteLine($"- {arg}");
                }
            }
            else
            {
                Console.WriteLine("No command-line arguments provided.");
            }

            Console.WriteLine("\nPress any key to exit.");
            Console.ReadKey();
        }
    }
}