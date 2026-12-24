using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        int n = int.Parse(Console.ReadLine());

        List<int> lista = new List<int>();

        while (n > 0)
        {
            n = (n / 10) - 3 * (n % 10); // '/' mert nekunk nem kell az utolso szamjegy, % mert kell
            if (n >= 0)
            {
                lista.Add(n);
            }
        }
        
        if (n % 31 == 0)
        {
            Console.WriteLine("IGEN");
            Console.WriteLine(string.Join(' ', lista));
        }

        else
        {
            Console.WriteLine("NEM");
            Console.WriteLine(string.Join(' ', lista));
        }
    }
}