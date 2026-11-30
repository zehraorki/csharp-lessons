namespace lesson_44;

class Program
{
    static double CalculateAverage(double midterm, double finalExam)
    {
        return (midterm * 0.4) + (finalExam * 0.6);
    }

    static string GetLetter(double average)
    {
        string letterGrade;
        if(average>=90) letterGrade = "AA";
        else if(average>=85) letterGrade = "BA";
        else if(average>=80) letterGrade = "BB";
        else if(average>=70) letterGrade = "CB";
        else if(average>=60) letterGrade = "CC";
        else if(average>=55) letterGrade = "DC";
        else if (average >= 50) letterGrade = "DD";
        else letterGrade = "FF";
        return letterGrade;
    }
    static void Main(string[] args)
    {
        // Methods 2
        double[] midterms = { 85, 97, 95, 93, 100 };
        double[] finalExams = { 95,70,90,90,85 };

        for (int i = 0; i < midterms.Length; i++)
        {
            double avg = CalculateAverage(midterms[i], finalExams[i]);
            string grade = GetLetter(avg);
            Console.WriteLine($"Student {i+1}: {grade}");
        }

    }
}