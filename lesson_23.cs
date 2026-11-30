using System;
using System.Text;

namespace Lesson
{
    public class Program
    {
        public static void Main(string[] args)
        {
            // Stringbuilder - mutable
            StringBuilder sb =  new StringBuilder();
            sb.Append("Always ");
            sb.Append("smile. ");
            sb.Append("Life ");
            sb.Append("can be ");
            sb.Append("tough! ");

            Console.WriteLine(sb.ToString());

        }
    }
}