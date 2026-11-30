namespace lesson_56;

internal interface IVehicle
{
    double calculateRentalPrice(int dayCount);
}

internal interface ISpeed
{
    double maxSpeed();
}

internal class Car : IVehicle,ISpeed
{
    public double calculateRentalPrice(int dayCount)
    {
        return dayCount * 2500;
    }

    public double maxSpeed()
    {
        return 200;
    }
}
internal class Motorcycle : IVehicle,ISpeed
{
    public double calculateRentalPrice(int dayCount)
    {
        return dayCount * 1000;
    }
    public double maxSpeed()
    {
        return 160;
    }
}
internal class Truck : IVehicle,ISpeed
{
    public double calculateRentalPrice(int dayCount)
    {
        return dayCount * 10000;
    }
    public double maxSpeed()
    {
        return 140;
    }
}

internal class Program
{
    static void Main(string[] args)
    {
        // Interface
        Car v1 = new Car();
        Motorcycle v2 = new Motorcycle();
        Truck v3 = new Truck();
        Console.WriteLine($"Car Max Speed: {v1.maxSpeed()}\n3 Days- Car: {v1.calculateRentalPrice(3)}");
        Console.WriteLine("-----------------");
        Console.WriteLine($"Motorcycle Max Speed: {v2.maxSpeed()}\n3 Days- Motorcycle: {v2.calculateRentalPrice(3)}");
        Console.WriteLine("-----------------");
        Console.WriteLine($"Truck Max Speed: {v3.maxSpeed()}\n3 Days- Truck: {v3.calculateRentalPrice(3)}");

        
        
    }
}