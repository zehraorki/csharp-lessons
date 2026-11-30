using System;

namespace Lesson
{
    public class Program
    {
        public static void Main(string[] args)
        {
            // Ternary Operator
            
            // (condition) ? expressionTrue : expressionFalse;
            int age = 34;
            string result = (age >= 18) ? "Adult" : "Underage";
            Console.WriteLine(result);
            int x = 55;
            int y = 6;
            int max= (x>y) ?  x : y;
            Console.WriteLine("Max : "+max);


        }
    }
}