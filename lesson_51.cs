namespace lesson_51;

class Person
{
    private string name;
    private int age;
    public string Name { get; set; }
    public int Age { get; set; }

    /*public string Name    //property
    {
        set { name = value; }   // set method
        get { return name; }    // get method
    }
    public int Age    //property
    {
        set { age = value; }   // set method
        get { return age; }    // get method
    }*/
}

class Program
{
    static void Main(string[] args)
    {
        // Encapsulation and Properties
        
        Person p1 = new Person();
        p1.Name = "Albert";
        p1.Age = 20;
        Console.WriteLine(p1.Name);
        Console.WriteLine(p1.Age);


    }
}