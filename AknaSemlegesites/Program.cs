using System;

namespace AknaSemlegesites
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int oszlopok;
            while (true)
            {
                Console.Write("Oszlopok száma (5-70): ");
                oszlopok = Convert.ToInt32(Console.ReadLine());
                if (oszlopok >= 5 && oszlopok <= 70) break;
                Console.WriteLine("Hibás érték!");
            }

            int sorok;
            while (true)
            {
                Console.Write("Sorok száma (5-20): ");
                sorok = Convert.ToInt32(Console.ReadLine());
                if (sorok >= 5 && sorok <= 20) break;
                Console.WriteLine("Hibás érték!");
            }

            int maxAkna = oszlopok * sorok / 10;
            if (maxAkna < 1) maxAkna = 1;

            int aknaSzam;
            while (true)
            {
                Console.Write("Hány akna legyen a pályán: ");
                aknaSzam = Convert.ToInt32(Console.ReadLine());
                if (aknaSzam >= 1 && aknaSzam <= maxAkna) break;
                Console.WriteLine($"A megengedett aknák száma: 1-{maxAkna}");
            }

            Random rand = new Random();
            int[,] palya = new int[sorok, oszlopok];

            int lerakva = 0;
            while (lerakva < aknaSzam)
            {
                int rSor = rand.Next(sorok);
                int rOszlop = rand.Next(oszlopok);
                if (palya[rSor, rOszlop] == 0)
                {
                    palya[rSor, rOszlop] = 1;
                    lerakva++;
                }
            }
        }
    }
}