using System.Collections;
namespace lesson_60;

class Program
{
    static void Main(string[] args)
    {
        // Queue 
        Queue <string> q1 = new Queue<string>();
        q1.Enqueue("Albert");
        q1.Enqueue("Benjamin");
        q1.Enqueue("Bob");
        q1.Enqueue("Charlie");

        foreach (var person in q1)
        {
            Console.WriteLine(person);
        }
        Console.WriteLine("*************");
        q1.Dequeue();
        foreach (var person in q1)
        {
            Console.WriteLine(person);
        }

    }
}