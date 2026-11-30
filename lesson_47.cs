namespace Lesson;

class Car
{
    public string color;
}

class Program
{
    static void Main(string[] args)
    {
        // OOP

        Car myCar = new Car();
        myCar.color = "yellow";
        Console.WriteLine(myCar.color);
        
        Car myCar2 = new Car();
        myCar2.color = "green";
        Console.WriteLine(myCar2.color);
    }
}
