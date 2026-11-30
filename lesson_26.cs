using System.Globalization;
using System.Runtime.InteropServices.JavaScript;

namespace Lesson;

class Program
{
    static void Main(string[] args)
    {
        // DateTime Struct
        DateTime dt = DateTime.UtcNow;
        Console.WriteLine($"DT: {dt} ");
        Console.WriteLine($"Local Time: {dt.ToLocalTime()}");
        Console.WriteLine($"Year: {dt.Year} ");
        Console.WriteLine($"Month: {dt.Month} ");
        Console.WriteLine($"Day: {dt.Day} ");
        Console.WriteLine($"Hour: {dt.Hour} ");
        Console.WriteLine($"Minute: {dt.Minute} ");
        Console.WriteLine($"Second: {dt.Second} ");
        Console.WriteLine($"Day of the week: {dt.DayOfWeek} ");
        Console.WriteLine($"Day of the year: {dt.DayOfYear} ");
        Console.WriteLine($"Date: {dt.ToString("dd.MM.yyyy")}");
        Console.WriteLine($"Day: {dt.ToString("dddd")}");
        Console.WriteLine($"Month: {dt.ToString("MMMM")}");

        DateTime tomorrow = dt.AddDays(1);
        DateTime nextHour = dt.AddHours(2);
        DateTime nextMonth = dt.AddMonths(1);
        DateTime nextYear = dt.AddYears(1);
        Console.WriteLine(tomorrow);
        Console.WriteLine(nextHour);
        Console.WriteLine(nextMonth);
        Console.WriteLine(nextYear);

        string text = "01.02.2026";
        DateTime dt2 = DateTime.Parse(text,new CultureInfo("tr-TR"));
        Console.WriteLine("Text Date: "+dt2);

        DateTime start = new DateTime(2026, 11,02);
        DateTime end = new DateTime(2026, 11,18);
        TimeSpan difference = end - start;
        Console.WriteLine(difference);



    }
}