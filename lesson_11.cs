using System;

namespace Lesson
{
    public class Program
    {
        public static void Main(string[] args)
        {
            // Comparison Operators
            Console.WriteLine(7==8);
            Console.WriteLine(7!=9);
            int x = 4;
            int y = 5;
            Console.WriteLine(x>y);

            string name = "zehra";
            string name2 = "Zehra";

            Console.WriteLine(name.Equals(name2,StringComparison.CurrentCultureIgnoreCase));
        }
    }
}