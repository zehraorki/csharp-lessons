namespace lesson_35;

class Program
{
    static void Main(string[] args)
    {
        // Random Numbers
        
        // Integer
        Random rnd = new Random();
        int number = rnd.Next(1, 100);              // 1-100 
        Console.WriteLine($"Random number: {number}");
        
        // Double
        double number2 = rnd.NextDouble()*10;
        Console.WriteLine($"Random number: {number2}");
        double number3 = 5+rnd.NextDouble()*(10-5);  //5-10 
        Console.WriteLine($"Random number: {number3}");

        // Bool
        bool number4 = rnd.Next(2) == 0;
        Console.WriteLine($"Random number: {number4}");
        
        // Char
        char result = (char)rnd.Next(65,91);
        Console.WriteLine($"Random result: {result}");
    }
}