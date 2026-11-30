namespace lesson_55;
abstract class Animal
{
    public abstract void animalSound();
}

internal class Cat : Animal
{
    public override void animalSound()
    {
        Console.WriteLine("the cat says: miyav");
    }
}
internal class Dog : Animal
{
    public override void animalSound()
    {
        Console.WriteLine("the dog says: hav havv");
    }
}
internal class Cow : Animal
{
    public override void animalSound()
    {
        Console.WriteLine("the cow says: mö möö");
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Abstraction
        Animal a1 = new Cat();
        Animal a2 = new Dog();
        Animal a3 = new Cow();
        a1.animalSound();
        a2.animalSound();
        a3.animalSound();
        
    }
}