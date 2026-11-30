using System;

namespace Lesson
{
    public class Program
    {
        public static void Main(string[] args)
        {
            // User Input

            Console.Write("Please write your name: ");
            string name=Console.ReadLine();
            Console.Write("Please write your age: ");
            int age=Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Your Name: "+name);  
            Console.WriteLine("Your Age: "+age);  
            
        }
    }
}