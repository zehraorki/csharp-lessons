namespace lesson_42;

class Program
{
    static void MyMethod(string child1,string child2,string child3)
    {
        Console.WriteLine($"The youngest child is {child3}");
    }
    static int Sum(int a, int b)
    {
        return a + b;
    }
    
    static void Main(string[] args)
    {
        // Methods
        int result =Sum(3, 4);
        Console.WriteLine(result);
        MyMethod(child3:"Bruce",child1:"Albus",child2:"Wayne");
        
    }
}