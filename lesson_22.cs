using System;
using System.Runtime.InteropServices;

namespace Lesson
{
    public class Program
    {
        public static void Main(string[] args)
        {
            // Strings methods and properties 2
            string message = "Where have you, been all this time?";
            Console.WriteLine(message.Contains("you"));
            Console.WriteLine(message.Contains("where", StringComparison.InvariantCultureIgnoreCase));
            Console.WriteLine(message.Replace("you","they"));
            string[] result = message.Split(",");
            Console.WriteLine(result[0]);
            Console.WriteLine(result[1]);
            string[] names = { "Bruce", "Albus", "Gandalf", "Stark" };
            string result2 = String.Join(" - ",names);
            Console.WriteLine(result2);
            
            
            string message2 = "Hello World!";
            Console.WriteLine(message2.IndexOf("l"));
            Console.WriteLine(message2.Substring(0,4));

            string role = "hello";
            if (role.Equals("Hello", StringComparison.CurrentCultureIgnoreCase))
            {
                Console.WriteLine("Match");
            }
            else
            {
                Console.WriteLine("Not same");
            }

            string text = " ";
            Console.WriteLine(string.IsNullOrEmpty(role));
            Console.WriteLine(string.IsNullOrEmpty(text));
            Console.WriteLine(string.IsNullOrWhiteSpace(text));


        }
    }
}