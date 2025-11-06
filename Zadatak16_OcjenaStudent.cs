using System;

class Student
{
    public string Ime { get; set; }
    public string Prezime { get; set; }
    public int Bodovi { get; set; }

    public Student(string ime, string prezime, int bodovi)
    {
        Ime = ime;
        Prezime = prezime;
        Bodovi = bodovi;
    }

    public int IzracunajOcjenu()
    {
        if (Bodovi <= 50)
            return 5;
        else if (Bodovi <= 60)
            return 6;
        else if (Bodovi <= 70)
            return 7;
        else if (Bodovi <= 80)
            return 8;
        else if (Bodovi <= 90)
            return 9;
        else
            return 10;
    }

    public void PrikaziRezultat()
    {
        Console.WriteLine($"{Ime} {Prezime} - Bodovi: {Bodovi}, Ocjena: {IzracunajOcjenu()}");
    }
}

class Program
{
    static void Main()
    {
        Console.Write("Unesite ime: ");
        string ime = Console.ReadLine();

        Console.Write("Unesite prezime: ");
        string prezime = Console.ReadLine();

        Console.Write("Unesite broj bodova (0-100): ");
        if (!int.TryParse(Console.ReadLine(), out int bodovi) || bodovi < 0 || bodovi > 100)
        {
            Console.WriteLine("Neispravan unos bodova. Dozvoljen raspon je 0–100.");
            return;
        }

        Student student = new Student(ime, prezime, bodovi);
        student.PrikaziRezultat();
    }
}
