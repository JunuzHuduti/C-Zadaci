using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        var dict = new Dictionary<int, string>();

        Console.WriteLine("Unesite 4 riječi:");
        for (int i = 1; i <= 4; i++)
        {
            Console.Write($"Riječ {i}: ");
            string word = Console.ReadLine();
            dict[i] = word;
        }

        Console.Write("Unesite broj riječi koju želite ispisati (1-4): ");
        if (int.TryParse(Console.ReadLine(), out int broj) && dict.ContainsKey(broj))
        {
            Console.WriteLine("Riječ broj " + broj + " je: " + dict[broj]);
        }
        else
        {
            Console.WriteLine("Neispravan unos ili broj nije u rasponu 1-4.");
        }
    }
}
