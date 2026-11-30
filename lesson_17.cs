using System;

namespace Lesson
{
    public class Program
    {
        public static void Main(string[] args)
        {
            // Exercise 4
            Console.Write("Enter first number: ");
            if (!int.TryParse(Console.ReadLine(), out int firstNumber))
            {
                Console.WriteLine("Invalid input");
                return;
            }
            Console.Write("Enter second number: ");
            if (!int.TryParse(Console.ReadLine(), out int secondNumber))
            {
                Console.WriteLine("Invalid input");
                return;
            }
            Console.Write("Enter third number: ");
            if (!int.TryParse(Console.ReadLine(), out int thirdNumber))
            {
                Console.WriteLine("Invalid input");
                return;
            }

            int max = firstNumber;
            if(max < secondNumber) max = secondNumber;
            if(max < thirdNumber) max = thirdNumber;
            
            int min = firstNumber;
            if (min> secondNumber) min = secondNumber;
            if (min > thirdNumber) min = thirdNumber;

            Console.WriteLine("Max number is: " + max);
            Console.WriteLine("Min number is: " + min);


        }
    }
}