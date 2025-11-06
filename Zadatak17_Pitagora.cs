using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Pitagorina teorema - izračunavanje treće stranice pravouglog trougla");

        Console.Write("Unesi prvu stranicu: ");
        double side1 = Convert.ToDouble(Console.ReadLine());

        Console.Write("Unesi drugu stranicu: ");
        double side2 = Convert.ToDouble(Console.ReadLine());

        Console.Write("Da li su unete stranice katete (K) ili jedna kateta i hipotenuza (H)? [K/H]: ");
        string choice = Console.ReadLine().ToUpper();

        double result;

        if (choice == "K")
        {
            // Računamo hipotenuzu
            result = Math.Sqrt(Math.Pow(side1, 2) + Math.Pow(side2, 2));
            Console.WriteLine($"Hipotenuza iznosi: {result:F2}");
        }
        else if (choice == "H")
        {
            // Računamo drugu katetu
            result = Math.Sqrt(Math.Abs(Math.Pow(side1, 2) - Math.Pow(side2, 2)));
            Console.WriteLine($"Nepoznata kateta iznosi: {result:F2}");
        }
        else
        {
            Console.WriteLine("Nepoznata opcija. Pokreni ponovo i izaberi K ili H.");
        }
    }
}
