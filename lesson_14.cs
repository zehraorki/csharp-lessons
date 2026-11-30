using System;

namespace Lesson
{
    public class Program
    {
        public static void Main(string[] args)
        {
            // Exercise 2 
            Console.Write("Please enter exam score: ");
            int score = Convert.ToInt32(Console.ReadLine());
            Console.Write("Please enter absence days: ");
            int absence = Convert.ToInt32(Console.ReadLine());

            if (score >= 50)
            {
                if (absence < 5)
                {
                    Console.WriteLine("You passed the course");
                }
                else
                {
                    Console.WriteLine("You failed due to too many absences");
                }
            }
            else
            {
                Console.WriteLine("You failed the exam!");
            }

        }
    }
}