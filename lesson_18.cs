using System;

namespace Lesson
{
    public class Program
    {
        public static void Main(string[] args)
        {
            // Switch Statement
            string message;
            int day = 1;
            Console.Write("Enter the day of the week: ");
            if (!int.TryParse(Console.ReadLine(), out  day))
            {
                Console.WriteLine("Invalid input");
                return;
            }

            switch (day)
            {
                case 1: message = "Monday";    break;
                case 2: message = "Tuesday";   break;
                case 3: message = "Wednesday"; break;
                case 4: message = "Thursday";  break;
                case 5: message = "Friday";    break;
                case 6: message = "Saturday";  break;
                case 7: message = "Sunday";    break;
                default: message = "Invalid input"; break;
            }

            Console.WriteLine(message);

            
        }
    }
}