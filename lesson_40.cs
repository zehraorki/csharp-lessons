namespace lesson_40;

class Program
{
    static void Main(string[] args)
    {
        List<int> numbers = new List<int>();
        numbers.Add(10);
        numbers.Add(20);
        numbers.Add(30);

        foreach (int number in numbers)
        {
            Console.WriteLine(number);
        }

        Console.WriteLine($"Numbers Counts: {numbers.Count}");

        Console.WriteLine("*********");
        
        numbers.Add(40);
        foreach (int number in numbers)
        {
            Console.WriteLine(number);
        }
        Console.WriteLine($"Numbers Counts: {numbers.Count}");
        Console.WriteLine("*********");

        
        numbers.Remove(10);
        foreach (int number in numbers)
        {
            Console.WriteLine(number);
        }
        Console.WriteLine($"Numbers Counts: {numbers.Count}");
        
    }
}