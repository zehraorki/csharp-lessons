using System;

namespace Lesson
{
    struct Point
    {
        public int x;
        public int y;
    }
    public class Program
    {
        public static void Main(string[] args)
        {
            // struct

            Point p1;
            Point p2;
            p1.x = 10;
            p1.y = 20;
            p2.x = 30;
            p2.y = 40;

            Console.WriteLine($"P1.x = {p1.x}, P1.y = {p1.y}");
            Console.WriteLine($"P2.x = {p2.x}, P2.y = {p2.y}");



        }
    }
}