using System;

class Program
{
    static void Main()
    {
        Console.Write("Unesite tekst: ");
        string s = Console.ReadLine();

        char[] arr = s.ToCharArray();
        Array.Reverse(arr);

        string obrnuto = new string(arr);
        Console.WriteLine("Obrnuti tekst: " + obrnuto);
    }
}
