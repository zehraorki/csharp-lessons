namespace Lesson;

class Program
{
    static void Main(string[] args)
    {
        // Do While Loop

        /* int x = 0;

        do
        {
            Console.WriteLine("I'm inside a do-while loop");
            x++;
        } while (x < 0);*/

        int choice, number = 0, number2;
        do
        {
            Console.WriteLine("1-Addition");
            Console.WriteLine("2-Subtracting");
            Console.WriteLine("3-Exit");

            Console.Write("Please enter a choice: ");
            choice = Convert.ToInt32(Console.ReadLine());
            switch (choice)
            {
                case 1: Console.Write("Enter a number: ");
                    number2 = Convert.ToInt32(Console.ReadLine());
                    number += number2;
                    Console.WriteLine($"\nAdded. New number: {number}");
                    break;
                case 2: Console.Write("Enter a number: ");
                    number2 = Convert.ToInt32(Console.ReadLine());
                    number -= number2;
                    Console.WriteLine($"\nDone. New number: {number}");
                    break;
                case 3: Console.WriteLine("Exiting");
                    break;
                default: Console.WriteLine("Invalid choice"); 
                    break;
            }
        } while (choice != 3) ;
    }
}