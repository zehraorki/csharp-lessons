namespace lesson_46;

class Program
{
    static void Main(string[] args)
    {
        // Folders
        Directory.CreateDirectory("myNewFolder");
        File.WriteAllText("fileText.txt", "Hello World");
        string[] files = Directory.GetFiles(".");
        foreach (string file in files)
        {
            Console.WriteLine(file);
        }

        using (StreamWriter sw = new StreamWriter("myNewFolder/fileText.txt"))
        {
            sw.Write("Hello ");
            sw.Write("StreamWriter ");
            sw.Write("Class");
        }

        using (StreamReader sr = new StreamReader("myNewFolder/fileText.txt"))
        {
            string line;
            while ((line = sr.ReadLine()) != null)
            {
                Console.WriteLine(line);
            }
        }
        /*
        string readtext = File.ReadAllText("myNewFolder/fileText.txt");
           Console.WriteLine(readtext);

         */
        
    }
}