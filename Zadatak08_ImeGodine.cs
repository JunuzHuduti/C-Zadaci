using System;

class Osoba
{
    public string Ime;
    public int Godine;
}

class Program
{
    static void Main()
    {
        Osoba o = new Osoba();

        Console.Write("Unesite ime: ");
        o.Ime = Console.ReadLine();

        Console.Write("Unesite godine: ");
        string input = Console.ReadLine();
        o.Godine = int.Parse(input);

        Console.WriteLine(o.Ime + " ima " + o.Godine + " godina.");
    }
} 
