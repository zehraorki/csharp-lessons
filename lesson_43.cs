namespace lesson_43;

class Program
{
    static int MySum(int x)
    {
        return x;
    }
    static int MySum(int x, int y)
    {
        return x + y;
    }
    /*static double MySum(double x)
    {
        return x;
    }
    static int MySum(int x)
    {
        return x;
    }*/
    static void Main(string[] args)
    {
        // Methods Overloading

        int result = MySum(2);
        int result2 = MySum(3, 5);
        Console.WriteLine(result);
        Console.WriteLine(result2);

    }
}