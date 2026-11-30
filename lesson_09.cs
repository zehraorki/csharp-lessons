using System;

namespace Lesson
{
    public class Program
    {
        public static void Main(string[] args)
        {
            // C# Assignment Operators  
            int number = 7;
            number += 12;
            number %= 14;
            Console.WriteLine(number);
            
            // C# Bitwise Assignment Operators
            byte x = 6;  // 0 0 0 0 0 1 1 0
              //3 ->>    // 0 0 0 0 0 0 1 1
            // x &= 3;   // 0 0 0 0 0 0 1 0  ->>> 2
             x ^= 3;   // 0 0 0 0 0 1 0 1  ->>> 5
            //x |= 3;      // 0 0 0 0 0 1 1 1  ->>> 7
            Console.WriteLine(x);


        }
    }
}