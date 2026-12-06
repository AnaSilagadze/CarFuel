using System;
using System.Globalization;

namespace CarFuel
{
    public class ConsoleInputReader
    {
        private const byte MaxAttempts = 3; //max num of attempts for user input before returning null

        public DateOnly? ReadDate(string prompt) //method to read a date input from the console, returns null if invalid input is given after max attempts
        {
            for (int i = 0; i < MaxAttempts; i++)
            {
                Console.Write(prompt);
                string input = (Console.ReadLine() ?? "").Trim();
                if (DateOnly.TryParseExact(input, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsed))
                {
                    return parsed;
                }
                Console.WriteLine("Invalid input.");
            }
            return null;
        }

        public int? ReadInt(string prompt) //method to read an integer input from the console, returns null if invalid input is given after max attempts
        {
            for (int i = 0; i < MaxAttempts; i++)
            {
                Console.Write(prompt);
                string input = (Console.ReadLine() ?? "").Trim();
                if (int.TryParse(input, out var parsed))
                {
                    return parsed;
                }
                Console.WriteLine("Invalid input.");
            }
            return null;
        }

        public decimal? ReadDecimal(string prompt) //method to read a decimal input from the console, returns null if invalid input is given after max attempts
        {
            for (int i = 0; i < MaxAttempts; i++)
            {
                Console.Write(prompt);
                string input = (Console.ReadLine() ?? "").Trim();
                if (decimal.TryParse(input, NumberStyles.Number, CultureInfo.InvariantCulture, out var parsed))
                {
                    return parsed;
                }
                Console.WriteLine("Invalid input.");
                
            }
            return null;
        }
    }
}