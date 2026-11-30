using System;

namespace Lesson
{
    public class Program
    {
        public static void Main(string[] args)
        {
            // Type Casting
            int number = 7;
            double number2 = number;
            Console.WriteLine(number);
            Console.WriteLine(number2);

            double x = 4.5;
            int y =(int) x;
            Console.WriteLine(x);
            Console.WriteLine(y);

            string text = "1234 ";
            int myNumber=Convert.ToInt32(text);
            //int myNumber=int.Parse(text);      (string->int)
            //string newText=myNumber.ToString();
            Console.WriteLine(text+1);
            Console.WriteLine(myNumber+1);
            Console.WriteLine("19.49: "+Convert.ToInt32(19.49));
            Console.WriteLine("19.50: "+Convert.ToInt32(19.50));
            Console.WriteLine(Convert.ToInt32(true));
        }
    }
}