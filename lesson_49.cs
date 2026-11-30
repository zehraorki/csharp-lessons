namespace lesson_49;

class Car
{
    public string model;

    public Car()  // Constructor method
    {
        model = "Qashqai";
    }
    

    public Car(string modelName)
    {
        model = modelName;
    }

    public int Message()
    {
        return 7;

    }
}

class Program
{
    static void Main(string[] args)
    {
        // Constructors
        Car c1 = new Car();
        Console.WriteLine(c1.model);
        Car c2 = new Car("Suberb");
        Console.WriteLine(c2.model);

    }
}