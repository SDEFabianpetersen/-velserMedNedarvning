using System;

public class Vehicle
{
    public string Brand { get; set; }
    public int MaxSpeed { get; set; }
    public virtual void Drive() => Console.WriteLine("The vehicle is moving");
}

public class Car : Vehicle
{
    public int NumberOfDoors { get; set; }
    public override void Drive() => Console.WriteLine("The car is driving");
}

public class Bicycle : Vehicle
{
    public bool HasBell { get; set; }
    public override void Drive() => Console.WriteLine("The bicycle is pedaling");
}
