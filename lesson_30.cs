namespace Lesson;

class Program
{
    static void Main(string[] args)
    {
        // For Loop

        int sum = 0;
        Console.Write("Enter a number: ");
        if (!int.TryParse(Console.ReadLine(), out int number))
        {
            Console.WriteLine("Invalid input");
        }
        else
        {
            for (int i = 1; i <= number; i++)
            {
                sum += i;
            }
        }

        Console.WriteLine($"The sum of the numbers from 1 to {number} is : {sum}");
        
    }
}