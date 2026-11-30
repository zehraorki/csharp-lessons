namespace lesson_45;

class Program
{
    static void Main(string[] args)
    {
        // Files
        string message = "Hello C# files";
        File.WriteAllText("myFile.txt",message);
        Console.WriteLine(Directory.GetCurrentDirectory() );
        string readText = File.ReadAllText("myFile.txt");
        Console.WriteLine(readText);
        File.AppendAllText("myFile.txt", "\nNew line added");
        readText = File.ReadAllText("myFile.txt");
        Console.WriteLine(readText);
        if (File.Exists("myFile.txt"))
        {
            Console.WriteLine("File exists");
        }
        else
        {
            Console.WriteLine("File not found");
        }
    }
}