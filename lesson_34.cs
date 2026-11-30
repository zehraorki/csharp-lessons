namespace lesson_34;

class Program
{
    static void Main(string[] args)
    {
        // Break and Continue

        for (int i = 1; i <= 10; i++)
        {
            if (i == 7) break;
            Console.WriteLine(i);
        }

        Console.WriteLine("****************");
        for (int j = 1; j <= 10; j++)
        {
            if (j == 7) continue;
            Console.WriteLine(j);
        }
    }
}