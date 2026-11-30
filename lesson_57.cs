namespace lesson_57;

internal class Car
{
    public string color = "black";

    public void Start()         // Instance method
    {
        Console.WriteLine("Car started");
        Console.WriteLine(color);
    }
}

internal class MathHelper
{
    public static int Add(int a, int b)    // Static method
    {
        return a + b;
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Static methods & Instance methods
        Car c1 = new Car();
        c1.Start();  // instance method
        Console.WriteLine($"{MathHelper.Add(1, 26)}");   // static method
        Console.WriteLine(Math.Sqrt(64));
        
    }
}