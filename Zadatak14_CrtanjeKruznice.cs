using System;

class Program
{
    static void Main()
    {
        Console.Write("Unesite radijus kružnice: ");
        if (!int.TryParse(Console.ReadLine(), out int radius) || radius <= 0)
        {
            Console.WriteLine("Molimo unesite pozitivan cijeli broj.");
            return;
        }

        double yScale = 0.5; // Skaliranje Y ose da se dobije kružnica

        for (double y = -radius; y <= radius; y++)
        {
            for (double x = -radius; x <= radius; x++)
            {
                double distance = Math.Sqrt(x * x + (y / yScale) * (y / yScale));
                if (Math.Abs(distance - radius) < 0.5)
                    Console.Write("+");
                else
                    Console.Write(" ");
            }
            Console.WriteLine();
        }
    }
}
