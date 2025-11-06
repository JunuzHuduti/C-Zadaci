using System;
using System.Collections.Generic;

class Animal
{
    public string Name { get; set; }
    public string Sound { get; set; }

    public Animal(string name, string sound)
    {
        Name = name.ToLower();
        Sound = sound.ToLower();
    }

    public bool CheckSound(string inputSound)
    {
        return Sound == inputSound.ToLower();
    }
}

class Program
{
    static void Main()
    {
        // Unaprijed definirane životinje i njihovi glasovi
        var animals = new Dictionary<string, Animal>
        {
            { "macka", new Animal("macka", "mjau") },
            { "pas", new Animal("pas", "vau") },
            { "pjetao", new Animal("pjetao", "kukuriku") },
            { "zaba", new Animal("zaba", "kre kre") }
        };

        Console.Write("Unesi zivotinju: ");
        string inputAnimal = Console.ReadLine()?.ToLower().Trim();

        Console.Write("Unesi glasanje: ");
        string inputSound = Console.ReadLine()?.ToLower().Trim();

        if (animals.ContainsKey(inputAnimal))
        {
            Animal a = animals[inputAnimal];
            if (a.CheckSound(inputSound))
            {
                Console.WriteLine("Tacno! " + a.Name + " se glasa '" + a.Sound + "'.");
            }
            else
            {
                Console.WriteLine("Greska: " + a.Name + " se ne glasa '" + inputSound + "'.");
            }
        }
        else
        {
            Console.WriteLine("Greska: Nepoznata zivotinja '" + inputAnimal + "'.");
        }
    }
}