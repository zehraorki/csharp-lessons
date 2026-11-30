namespace lesson_41;

class Program
{
    static void Main(string[] args)
    {
        // Exercise
        Random rd = new Random();
        int number = rd.Next(1, 101);
        int guessCount = 10, guess, score=0,i=0;
        bool isWin=false;
        Console.WriteLine($"Guess a number between 1 and 100");
        
        while (true)
        {
            Console.Write($"{i+1}. Guess: ");
            if (int.TryParse(Console.ReadLine(), out guess)&& guess>=1 && guess<=100)
            {
                if (guess > number)
                {
                    Console.WriteLine("Too big!");
                }else if (guess < number)
                {
                    Console.WriteLine("Too small!");
                }
                else
                {
                    Console.WriteLine("Correct!");
                    isWin=true;
                    break;
                }
            }
            else
            {
                Console.WriteLine("Invalid input");
                continue;
            }
            guessCount--;
            i++;
            if (guessCount == 0)
            {
                isWin=false;
                break;
            }
        }

        if (isWin)
        {
            score = (10-i) * 10;
            Console.WriteLine("You won the game!");
            Console.WriteLine($"Score: {score}");
            
        }
        else
        {
            Console.WriteLine("You lost the game!");
            Console.WriteLine("The number is: " + number);
        }
        
        
        
    }
}