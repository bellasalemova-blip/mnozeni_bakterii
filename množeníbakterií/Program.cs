using System;
using System.Numerics;
using System.Threading;

namespace MnozeniBakterii
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Zadej pocet cyklu:");
            string vstup = Console.ReadLine();
            int vteriny = int.Parse(vstup);
            {
            BigInteger bakterie = 2;
            int krok = 1;
            while (krok <= vteriny)
            
                bakterie = bakterie * 2;
                Console.WriteLine(krok * 10 + " minut: " + bakterie);
                Thread.Sleep(1000);
                krok += 1;
            }
            Console.ReadLine();
        }
    }
}