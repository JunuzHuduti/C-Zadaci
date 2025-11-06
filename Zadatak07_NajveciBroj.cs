using System;

class Program
{
    static void Main()
    {
    Console.WriteLine("Unesite prvi broj za poredenje: ");
    int a = int.Parse(Console.ReadLine());
    Console.WriteLine("Unesite drugi broj za poredenje: ");
    int b = int.Parse(Console.ReadLine());
    Console.WriteLine("Unesite treci broj za poredenje: ");
    int c = int.Parse(Console.ReadLine());
    int max = Math.Max(a, Math.Max(b, c));
    Console.WriteLine("Najveci broj je: " + max);
    }
}