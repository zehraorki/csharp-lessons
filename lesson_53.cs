namespace lesson_53;

internal class Vehicle
{
    protected string brand;
    protected int speed;
    public void honk()
    {
        Console.WriteLine("Bip,Biip!");
    }

    public void Start()
    {
        Console.WriteLine("Vehicle started..");
        Console.WriteLine($"Vehicle brand: {brand}");
        Console.WriteLine($"Vehicle speed: {speed}");
        Console.WriteLine("------------");
    }
}

internal class Car : Vehicle
{
    public int doorCount;

    public Car()
    {
        brand = "Skoda";
        speed = 220;
    }
}

internal class Motorcycle : Vehicle
{
    public bool hasHelmetBox;

    public Motorcycle()
    {
        brand = "Yamaha";
        speed = 180;
    }
}

internal class Truck : Vehicle
{
    public int loadCapacity;

    public Truck()
    {
        brand = "Mercedes-Benz";
        speed = 140;
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Inheritance 2
        Car c1 = new Car();
        c1.doorCount = 4;
        c1.Start();
        Console.WriteLine($"Car door count:{c1.doorCount}");
        Console.WriteLine("\n--------------------\n");
        
        Motorcycle m1 = new Motorcycle();
        m1.hasHelmetBox = true;
        m1.Start();
        Console.WriteLine($"Motorcycle helmet box:{m1.hasHelmetBox}");
        Console.WriteLine("\n--------------------\n");
        
        Truck t1 = new Truck();
        t1.loadCapacity = 12;
        t1.Start();
        Console.WriteLine($"Truck load:{t1.loadCapacity}");
        Console.WriteLine("\n--------------------\n");
        
    }
}