namespace lesson_54;

internal class Animal
{
    public virtual void animalSound()
    {
        Console.WriteLine("the animal makes a sound");
    }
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
        // Polymorphism
        Animal a1 = new Animal();
        Animal a2 = new Cat();
        Animal a3 = new Dog();
        Animal a4 = new Cow();
        
        a1.animalSound();
        a2.animalSound();
        a3.animalSound();
        a4.animalSound();
        
        
    }
}