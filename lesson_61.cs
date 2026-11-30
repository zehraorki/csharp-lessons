namespace lesson_61;
using System.Collections;

class Program
{
    static void Main(string[] args)
    {
        // Stack 
        Stack <string> s1 = new Stack<string>();
        s1.Push("Albert");
        s1.Push("Benjamin");
        s1.Push("Bob");
        s1.Push("Charlie");

        foreach (var person in s1)
        {
            Console.WriteLine(person);
        }
        Console.WriteLine("*************");
        s1.Pop();
        foreach (var person in s1)
        {
            Console.WriteLine(person);
        }

    }
}