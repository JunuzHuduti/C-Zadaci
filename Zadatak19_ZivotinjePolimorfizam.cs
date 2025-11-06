using System;
using System.Collections.Generic;

abstract class Animal
{
    public abstract string Name { get; }
    public abstract string Sound { get; }

    public bool CheckSound(string inputSound)
    {
        return Sound.Equals(inputSound.Trim().ToLower());
    }
}

class Cat : Animal
{
    public override string Name => "macka";
    public override string Sound => "mjau";
}

class Dog : Animal
{
    public override string Name => "pas";
    public override string Sound => "vau";
}

class Rooster : Animal
{
    public override string Name => "pjetao";
    public override string Sound => "kukuriku";
}

class Frog : Animal
{
    public override string Name => "zaba";
    public override string Sound => "kre kre";
}

class Program
{
    static void Main()
    {
        var animals = new List<Animal>
        {
            new Cat(),
            new Dog(),
            new Rooster(),
            new Frog()
        };

        Console.Write("Unesi zivotinju: ");
        string inputAnimal = Console.ReadLine()?.Trim().ToLower();

        Console.Write("Unesi glasanje: ");
        string inputSound = Console.ReadLine()?.Trim().ToLower();

        Animal found = animals.Find(a => a.Name == inputAnimal);

        if (found != null)
        {
            if (found.CheckSound(inputSound))
            {
                Console.WriteLine($"Tacno! {found.Name} se glasa '{found.Sound}'.");
            }
            else
            {
                Console.WriteLine($"Greska: {found.Name} se ne glasa '{inputSound}'.");
            }
        }
        else
        {
            Console.WriteLine($"Greska: Nepoznata zivotinja '{inputAnimal}'.");
        }
    }
}
