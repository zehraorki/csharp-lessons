namespace Lesson;

class Program
{
    static void Main(string[] args)
    {
        // Math
        int number = -4;
        double number2 = 4.69;
        Console.WriteLine($"PI value: {Math.PI}");
        Console.WriteLine($"Euler's number: {Math.E}");
        Console.WriteLine($"Absolute value: {Math.Abs(number)}");
        Console.WriteLine($"2^3 : {Math.Pow(2,3)}");
        Console.WriteLine($"Sqrt(16): {Math.Sqrt(16)}");
        Console.WriteLine($"Max number (16,25): {Math.Max(16,25)}");
        Console.WriteLine($"Min number (16,25): {Math.Min(16,25)}");
        Console.WriteLine($"Number is {Math.Round(number2)}");
    }
}