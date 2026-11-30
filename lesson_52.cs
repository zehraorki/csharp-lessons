namespace lesson_52;

internal class Person    // base class
{
    public string name;
    public int age;

    public Person(string n, int a)
    {
        name = n;
        age = a;
    }

    protected void Speak()
    {
        Console.WriteLine("Speaking...");
    }
}
internal class Student : Person   // derived class
{
    public int grade;
    public Student(string n, int a,int g) : base(n, a)
    {
        grade = g;
    }

    public void Voice()
    {
        Speak();
    }
}
internal class Teacher : Person   // derived class
{
    public string subject;
    public Teacher(string n, int a,string s) : base(n, a)
    {
        subject = s;
    }
}


class Program
{
    static void Main(string[] args)
    {
        // Inheritance
        Student s1 = new Student("Bruce",20,86);
        /*s1.name = "John";
        s1.age = 18;
        s1.grade = 90;*/
        Console.WriteLine($"Student's Name: {s1.name}\nStudent's Age: {s1.age}\nStudent's Grade: {s1.grade}");
        s1.Voice();
        Console.WriteLine("--------------------");
        
        Teacher t1 = new Teacher("Albert",40,"C++");
        /*t1.name = "Jane";
        t1.age = 30;
        t1.subject = "C#";*/
        Console.WriteLine($"Teacher's Name: {t1.name}\nTeacher's Age: {t1.age}\nTeacher's Subject: {t1.subject}");
        
        
        
    }
}