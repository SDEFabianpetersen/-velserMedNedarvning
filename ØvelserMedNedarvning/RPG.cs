using System;

public class Character
{
    public string Name { get; set; }
    public int Health { get; set; }
    public virtual int Attack() => 5;
}

public class Warrior : Character
{
    public int Strength { get; set; }
    public override int Attack() => Strength * 2;
}

public class Mage : Character
{
    public int Mana { get; set; }
    public override int Attack() => Mana / 2;
}