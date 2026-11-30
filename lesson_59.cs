namespace lesson_59;
using System.Collections;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        // Dictionary
        Dictionary<int,string> students = new Dictionary<int,string>();
        students.Add(1000,"Bruce");
        students.Add(1001,"Bob");
        students.Add(1002,"Albus");
        students.Add(1003,"Gandalf");

        Console.WriteLine(students[1002]);
        Console.WriteLine(students[1003]);
        Console.WriteLine("*************");
        foreach (KeyValuePair<int, string> item in students)
        {
            Console.WriteLine($"{item.Key} - {item.Value}");
        }
        
    }
}