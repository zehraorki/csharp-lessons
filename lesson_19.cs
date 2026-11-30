using System;

namespace Lesson
{
    public class Program
    {
        public static void Main(string[] args)
        {
            // Switch Statement
            int day = 1;
            Console.Write("Enter the day of the week: ");
            if (!int.TryParse(Console.ReadLine(), out  day))
            {
                Console.WriteLine("Invalid input");
                return;
            }

            string message = day switch
            {
                1 => "Monday",
                2 => "Tuesday",
                3 => "Wednesday",
                4 => "Thursday",
                5 => "Friday",
                6 => "Saturday",
                7 => "Sunday",
                _ => "Invalid input"
            };

            Console.WriteLine(message);

            
        }
    }
}