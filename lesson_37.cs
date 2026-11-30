namespace lesson_37;

class Program
{
    static void Main(string[] args)
    {
        // Array
        // int[] notes = { 77, 97, 93, 68, 56, 87,43 };
        // string[] fruits = new string[4];
        string[] fruits = { "Apple", "Orange", "Pineapple", "Grape" };
        foreach (string fruit in fruits)
        {
            Console.WriteLine(fruit);
        }

        double[] notes=new double[3];
        string[] labels = {"1st Midterm", "2nd Midterm", "Final" };
        Console.WriteLine("Enter your 2 midterm and final notes: ");
        for (int i = 0; i < notes.Length; i++)
        {
            while (true)
            {
                Console.Write($"{labels[i]}: ");
                if (double.TryParse(Console.ReadLine(), out notes[i])&& notes[i] >= 0 && notes[i] <= 100)
                {
                    break;
                }
                    Console.WriteLine("Invalid input!!"); 
                
            }
        }

        double point = (notes[0] + notes[1]) / 2 * 0.4 + (notes[2] * 0.6);
        Console.WriteLine("Your point: " + point);

        if (point >= 50)
        {
            Console.WriteLine("Status: Passed");
        }
        else
        {
            Console.WriteLine("Status: Failed");
        }
    }
}