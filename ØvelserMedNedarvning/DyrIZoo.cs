using System;

public abstract class Animal
{
    public string Name { get; set; }
    public abstract void MakeSound();
    public void Feed() => Console.WriteLine("Feeding the animal");
}

public class Lion : Animal
{
    public override void MakeSound() => Console.WriteLine("Roar!");
}

public class Elephant : Animal
{
    public override void MakeSound() => Console.WriteLine("Toot!");
}

public class Parrot : Animal
{
    public override void MakeSound() => Console.WriteLine("Hello!");
}