using System;
using System.Collections.Generic;
using System.Linq;

class Student
{
    public string Ime { get; set; }
    public string Prezime { get; set; }
    public int GodinaStudija { get; set; }

    public Student(string ime, string prezime, int godinaStudija)
    {
        Ime = ime;
        Prezime = prezime;
        GodinaStudija = godinaStudija;
    }

    public void Prikazi()
    {
        Console.WriteLine($"{Ime} {Prezime} - {GodinaStudija}. godina");
    }
}

class Program
{
    static void Main()
    {
        List<Student> studenti = new List<Student>();

        for (int i = 1; i <= 4; i++)
        {
            Console.WriteLine($"Unos podataka za studenta {i}:");

            Console.Write("Ime: ");
            string ime = Console.ReadLine();

            Console.Write("Prezime: ");
            string prezime = Console.ReadLine();

            Console.Write("Godina studija (1-4): ");
            if (!int.TryParse(Console.ReadLine(), out int godina) || godina < 1 || godina > 5)
            {
                Console.WriteLine("Neispravan unos. Pokusajte ponovo.");
                i--; // ponovi unos za istog studenta
                continue;
            }

            studenti.Add(new Student(ime, prezime, godina));
            Console.WriteLine();
        }

        // Sortiranje od veće ka manjoj godini
        var sortirani = studenti.OrderByDescending(s => s.GodinaStudija).ToList();

        Console.WriteLine("Studenti sortirani po godini studija (od veće ka manjoj):");
        foreach (var student in sortirani)
        {
            student.Prikazi();
        }
    }
}
