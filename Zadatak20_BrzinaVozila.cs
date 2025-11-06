using System;
using System.Collections.Generic;

// Bazna klasa
class Vehicle
{
    public virtual string Type => "Nepoznato vozilo";
    public virtual int MaxSpeed => 0;

    public virtual void ShowInfo()
    {
        Console.WriteLine($"{Type} ima maksimalnu brzinu {MaxSpeed} km/h.");
    }
}

// Izvedene klase
class Car : Vehicle
{
    public override string Type => "Automobil";
    public override int MaxSpeed => 220;
}

class Bicycle : Vehicle
{
    public override string Type => "Bicikl";
    public override int MaxSpeed => 30;
}

class Airplane : Vehicle
{
    public override string Type => "Avion";
    public override int MaxSpeed => 900;
}

class Train : Vehicle
{
    public override string Type => "Voz";
    public override int MaxSpeed => 300;
}

class Program
{
    static void Main()
    {
        List<Vehicle> vehicles = new List<Vehicle>
        {
            new Car(),
            new Bicycle(),
            new Airplane(),
            new Train()
        };

        Console.Write("Unesi tip vozila: ");
        string input = Console.ReadLine()?.Trim().ToLower();

        Vehicle selected = vehicles.Find(v => v.Type.ToLower() == input);

        if (selected != null)
        {
            selected.ShowInfo(); // Polimorfizam: poziva se metoda iz izvedene klase
        }
        else
        {
            Console.WriteLine("Greska: Nepoznato vozilo.");
        }
    }
}