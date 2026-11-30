using System;

namespace Lesson
{
    public class Program
    {
        public static void Main(string[] args)
        {
            // C# Left and Right Shift Assignment Operators

            byte number = 3;   // 0 0 0 0 0 0 1 1
           // number <<= 1;    // 0 0 0 0 0 1 1 0   left shift   x * (2 ^ n)
            number <<= 2;      // 0 0 0 0 1 1 0 0 
            // number >>= 1;   // 0 0 0 0 0 0 1 1   right shift  x / (2 ^ n )
            Console.WriteLine(number);
            
            sbyte number2 = -8;  // 1 1 1 1 1 0 0 0 
            number2 >>= 1;       // 1 1 1 1 1 1 0 0
            Console.WriteLine(number2);


        }
    }
}