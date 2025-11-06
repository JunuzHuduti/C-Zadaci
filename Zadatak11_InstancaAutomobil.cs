using System;

class Automobil
{
    public string Marka;
    public string Model;
    public int Godina;
}

class Program
{
    static void Main()
    {
        Automobil a = new Automobil();
        a.Marka = "Toyota";
        a.Model = "Corolla";
        a.Godina = 2020;
        Console.WriteLine($"{a.Marka} {a.Model} ({a.Godina})");
    }
}
