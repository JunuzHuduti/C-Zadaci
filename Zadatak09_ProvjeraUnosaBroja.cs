using System;

class Program
{
    static void Main()
    {
        Console.Write("Unesite broj: ");
        if (int.TryParse(Console.ReadLine(), out int v))
            Console.WriteLine("Broj je: " + v);
        else
            Console.WriteLine("Neispravan unos");
    }
}