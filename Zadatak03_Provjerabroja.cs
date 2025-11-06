using System;

class Program
{
    static void Main()
    {
        Console.Write("Unesite broj: ");
        int x = int.Parse(Console.ReadLine());
        if (x > 0) Console.WriteLine("Uneseni broj je pozitivan");
        else if (x < 0) Console.WriteLine("Uneseni broj je negativan");
        else Console.WriteLine("Uneseni broj je nula");
    }
}
