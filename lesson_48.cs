namespace lesson_48;

class Car
{
    public string color = "black";
    public int maxSpeed = 200;

    public void fullThrottle()
    {
        Console.WriteLine("The car is going as fast as it can");
    }
}

class Program
{
    static void Main(string[] args)
    {
        Car skoda = new Car();
        skoda.color = "black";
        skoda.maxSpeed = 160;
        Console.WriteLine($"Car color: {skoda.color}");
        Console.WriteLine($"Car maxSpeed: {skoda.maxSpeed}");
        skoda.fullThrottle();
        Console.WriteLine("-----------------");
        Car nissan = new Car();
        nissan.color = "red";
        nissan.maxSpeed = 190;
        Console.WriteLine($"Car color: {nissan.color}");
        Console.WriteLine($"Car maxSpeed: {nissan.maxSpeed}");
        nissan.fullThrottle();
        
    }
}