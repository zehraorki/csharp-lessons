namespace lesson_36;

class Program
{
    static void Main(string[] args)
    {
        // Random Numbers - Exercise

        Random rd = new Random();
        string password = "";

        for (int i = 0; i < 4; i++)
        {
            password += (char)rd.Next(65, 91);
            password += rd.Next(0, 10);
        }
        Console.WriteLine(password);
    }
}