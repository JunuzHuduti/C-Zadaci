using System;

class Program
{
    static void Main()
    {
        Console.Write("Prvi broj: ");
        int a = Convert.ToInt32(Console.ReadLine());
        Console.Write("Drugi broj: ");
        int b = Convert.ToInt32(Console.ReadLine());
        int suma = a + b;
        Console.WriteLine("Zbir je: " + suma);
    }
}
