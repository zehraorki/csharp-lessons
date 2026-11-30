using System;

namespace Lesson
{
    enum Direction
    {
        Left,
        Right = 10,
        Up,
        Down
    }
    public class Program
    {
        public static void Main(string[] args)
        {
            // Enum
            Direction move = Direction.Left;
            switch (move)
            {
                case Direction.Left: Console.WriteLine("Going Left"); break;    
                case Direction.Right: Console.WriteLine("Going Right"); break;
                case Direction.Up: Console.WriteLine("Going Up"); break;
                case Direction.Down: Console.WriteLine("Going Down"); break;
            }

            Console.WriteLine((int)move);
        }
    }
}