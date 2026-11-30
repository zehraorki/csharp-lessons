using System;

namespace Lesson
{
    public class Program
    {
        public static void Main(string[] args)
        {
            // Strings methods and properties
            string message = "   Hello World";

            Console.WriteLine("The length of the message string is: " + message.Length);
            Console.WriteLine("To Upper case: "+message.ToUpper());
            Console.WriteLine("To Lower case: "+message.ToLower());
            Console.WriteLine("Before: "+message);
            Console.WriteLine("After : " + message.Trim());
            

        }
    }
}