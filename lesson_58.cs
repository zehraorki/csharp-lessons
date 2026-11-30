namespace lesson_58;
using System.Collections;

class Program
{
    static void Main(string[] args)
    {
        // Collections
        ArrayList numbers = new ArrayList();
        numbers.Add("Albert");
        numbers.Add(5);
        numbers.Add(19.7);
        numbers.Add(true);

        foreach (var item in numbers)
        {
            Console.WriteLine(item);
        }

        Console.WriteLine("----------------");
        Console.WriteLine(numbers.Count);
        Console.WriteLine("----------------");
        numbers.Remove("Albert");
        foreach (var item in numbers)
        {
            Console.WriteLine(item);
        }
           
    }
}