using System;

namespace Lesson
{
    public class Program
    {
        public static void Main(string[] args)
        {
            // C# Nullable Types
            
            // int number = null; (error)
            int? number = null;         // value types --> double,float,byte,short,bool
            string name = null;    // reference types --> array,object,list,dictionary
            Console.WriteLine(number);
            Console.WriteLine(number.HasValue);   //true-false
            Console.WriteLine(number.GetValueOrDefault());   //Returns the value or the default
            int y = number ?? 0; //if number==null, y=0
            int t = Convert.ToInt32(number); // if number==null, t=0


        }
    }
}