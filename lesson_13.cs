using System;

namespace Lesson
{
    public class Program
    {
        public static void Main(string[] args)
        {
            // Conditions
            int age;
            Console.Write("Enter your age: ");
            age = Convert.ToInt32(Console.ReadLine());

            if (age < 0)
            {
                Console.WriteLine("Invalid age");
            }
            else if (age<18)
            {
                Console.WriteLine("You are underage");
            }
            else
            {
                Console.WriteLine("You are an adult");
            }

        }
    }
}