using System;

static class StringExtensions
{
    public static int WordCount(this string s) =>
        string.IsNullOrWhiteSpace(s) ? 0 :
        s.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length;
}

class Program
{
    static void Main()
    {
        Console.Write("Unesite tekst: ");
        string t = Console.ReadLine();

        Console.WriteLine($"Broj riječi u tekstu: {t.WordCount()}");
    }
}
