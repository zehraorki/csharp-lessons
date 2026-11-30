namespace lesson_38;

class Program
{
    static void Main(string[] args)
    {
        // Arrays
        
        string[] fruits = { "apple", "orange", "grape" };
        int[] numbers = {5,2,4,1,6,3,9};
        fruits.SetValue("cherry",2);
        Array.Sort(numbers);      //1,2,3,4,5,6,9
        Array.Reverse(numbers);   //9,6,5,4,3,2,1
        int index = Array.IndexOf(numbers, 5);
        //Console.WriteLine(index);
        //Array.Clear(numbers);
        int[] copy_array = new int[numbers.Length];
        Array.Copy(numbers, copy_array, numbers.Length);
        foreach (int number in copy_array)
        {
            Console.WriteLine(number);
        }

        Console.WriteLine($"Max Number: {numbers.Max()}");
        Console.WriteLine($"Min Number: {numbers.Min()}");
        int[] slice =  numbers[..4];
        foreach (int number in slice)
        {
            Console.Write($"{number} ");
        }

        Console.WriteLine();
        Console.WriteLine(numbers[^1]);
        Console.WriteLine(numbers[^2]);




    }
}