using System;

namespace Task1
{
    internal class Program
    {
        private static char GetFirstSymbol(string input)
        {
            if (string.IsNullOrEmpty(input))
                throw new ArgumentException("Input cannot be null or empty.", nameof(input));
            
            return input[0];
        }

        private static void Main(string[] args)
        {
            while (true)
            {
                try
                {
                    Console.Write("Enter a string: ");
                    string input = Console.ReadLine();
                    Console.WriteLine("First symbol: " + GetFirstSymbol(input));
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }
            }
        }
    }
}