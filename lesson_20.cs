using System;
using System.Diagnostics.Tracing;

namespace Lesson
{
    class Person
    {
        public string Name;
    }
    public class Program
    {
        public static void Main(string[] args)
        {
            // String (immutable)
            Person p1 = new Person();
            p1.Name = "Zehra";
            Person p2 = p1;
            Console.WriteLine(p1.Name);
            Console.WriteLine(p2.Name);

            // reference type
            p2.Name = "Ece";
            Console.WriteLine(p1.Name);
            Console.WriteLine(p2.Name);
            
            string message = "Hello";
            message = "World";
            Console.WriteLine(message);

            Console.WriteLine($"Hello {message}!");


        }
    }
}