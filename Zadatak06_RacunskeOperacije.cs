using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Unesite prvi broj:");
        int a = int.Parse(Console.ReadLine());

        Console.WriteLine("Unesite drugi broj:");
        int b = int.Parse(Console.ReadLine());

        Console.WriteLine("Odaberite računsku operaciju +, -, *, /:");
        char op = char.Parse(Console.ReadLine());

        switch (op)
        {
            case '+':
                Console.WriteLine("Zbir dva unesena broja je " + (a + b));
                break;
            case '-':
                Console.WriteLine("Razlika dva unesena broja je " + (a - b));
                break;
            case '*':
                Console.WriteLine("Proizvod dva unesena broja je " + (a * b));
                break;
            case '/':
                if (b != 0)
                    Console.WriteLine("Količnik dva unesena broja je " + ((double)a / b));
                else
                    Console.WriteLine("Greška: deljenje sa nulom nije dozvoljeno.");
                break;
            default:
                Console.WriteLine("Nepoznata operacija.");
                break;
        }
    }
}  
