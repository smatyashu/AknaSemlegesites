using System;
using System.Collections.Generic;

namespace AknaSemlegesites
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int oszlopok;
            int sorok;
            while (true)
            {
                Console.Write("Oszlopok száma (1-70): ");
                oszlopok = Convert.ToInt32(Console.ReadLine());
                Console.Write("Sorok száma (1-20): ");
                sorok = Convert.ToInt32(Console.ReadLine());
                if (oszlopok * sorok < 10)
                {
                    Console.WriteLine("Túl kevés a mezők száma!");
                }
                else if (oszlopok >= 1 && oszlopok <= 70 && sorok >= 1 && sorok <= 70)
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Hibás érték(ek)!");
                }
            }
            int aknaSzam;
            while (true)
            {
                Console.WriteLine("Adja meg hány akna legyen a pályán: ");
                aknaSzam = Convert.ToInt32(Console.ReadLine());
                if (aknaSzam > oszlopok * sorok / 10)
                {
                    Console.WriteLine("Túl sok aknát akartál lehelyezni!");
                    Console.WriteLine($"A megengedett aknák száma: 1-{oszlopok * sorok / 10}");
                }
                else
                {
                    break;
                }
            }
            Random rand = new Random();
            int[,] palya = new int[sorok, oszlopok];
            for (int i = 0; i < sorok; i++)
            {
                for (int j = 0; j < oszlopok; j++)
                {
                    palya[i, j] = 0;
                }
            }
            List<string> marVoltKoordinatak = new List<string>();
            for (int i = 0; i < aknaSzam; i++)
            {
                int randomKoordinataX = rand.Next(0, oszlopok - 1);
                int randomKoordinataY = rand.Next(0, sorok - 1);
                string koordinata = randomKoordinataY + ":" + randomKoordinataX;
                for (int j = 0; j < sorok; j++)
                {
                    for (int k = 0; k < oszlopok; k++)
                    {
                        if (j == randomKoordinataY && k == randomKoordinataX && marVoltKoordinatak.Contains(koordinata) == false)
                        {
                            palya[j, k] = 1;
                            marVoltKoordinatak.Add(koordinata);
                        }
                    }
                }
            }
            for (int i = 0; i < sorok; i++)
            {
                Console.WriteLine();
                for (int j = 0; j < oszlopok; j++)
                {
                    Console.Write(palya[i, j] + " ");
                }
            }
            while (true)
            {
                Console.Write("Kérek egy koordinátát (1:1 formátum, de az indexeket nézzük): ");
                string tipp = Console.ReadLine();
                if (marVoltKoordinatak.Count == 0)
                {
                    Console.WriteLine("Nyertél!");
                    break;
                }
                else if (marVoltKoordinatak.Contains(tipp))
                {
                    Console.WriteLine("Talált, süllyedt!");
                    marVoltKoordinatak.Remove(tipp);
                }
            }
        }
    }
}