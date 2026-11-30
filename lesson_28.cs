namespace Lesson;

class Program
{
    static void Main(string[] args)
    {
        // While Loop

        int estimate = 0, targetNumber = 23, guessCount = 0;
        while (estimate != targetNumber)
        {
            Console.Write("Enter number: ");
            if (int.TryParse(Console.ReadLine(), out estimate))
            {
                if (estimate > targetNumber)
                {
                    Console.WriteLine("Too high! Try again!");
                }
                else if (estimate < targetNumber)
                {
                    Console.WriteLine("Too low! Try again!");
                }
            }
            else
            {
                Console.WriteLine("Invalid Input!");
            }
            guessCount++;
        }

        Console.WriteLine("You found the number: " + estimate);
        Console.WriteLine("You found the number in " + guessCount + " attempts.");
    }
}