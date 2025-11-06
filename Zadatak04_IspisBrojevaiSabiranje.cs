using System;

class Program
{
    static void Main()
    {
        Console.Write("Unesite kolicinu brojeva n: ");
        int n = int.Parse(Console.ReadLine());
        int sum = 0;
        for (int i = 1; i <= n; i++)
        {
            Console.Write(i + " ");
            sum += i;
        }
        Console.WriteLine("\nSuma brojeva od 1 do " + n + " je: " + sum);
    }
}
