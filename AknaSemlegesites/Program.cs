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
                Console.Clear();
                Console.Write("Oszlopok száma (5-70): ");
                string bekeres = Console.ReadLine();
                if (!int.TryParse(bekeres, out oszlopok))
                {
                    Console.WriteLine("Hibás érték!");
                    Console.ReadKey();
                    continue;
                }
                if (oszlopok >= 5 && oszlopok <= 70) break;
                Console.WriteLine("Hibás érték!");
                Console.ReadKey();
            }

            int sorok;
            while (true)
            {
                Console.Clear();
                Console.Write("Sorok száma (5-20): ");
                string bekeres = Console.ReadLine();
                if (!int.TryParse(bekeres, out sorok))
                {
                    Console.WriteLine("Hibás érték!");
                    Console.ReadKey();
                    continue;
                }
                if (sorok >= 5 && sorok <= 20) break;
                Console.WriteLine("Hibás érték!");
                Console.ReadKey();
            }

            int maxAkna = oszlopok * sorok / 10;
            if (maxAkna < 1) maxAkna = 1;

            int aknaSzam;
            while (true)
            {
                Console.Clear();
                Console.Write($"Hány akna legyen a pályán (1-{maxAkna}): ");
                string bekeres = Console.ReadLine();
                if (!int.TryParse(bekeres, out aknaSzam))
                {
                    Console.WriteLine("Hibás érték!");
                    Console.ReadKey();
                    continue;
                }
                if (aknaSzam >= 1 && aknaSzam <= maxAkna) break;
                Console.WriteLine($"A megengedett aknák száma: 1-{maxAkna}");
                Console.ReadKey();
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

            int lovesek = 0;
            int talalatok = 0;
            int maradt = aknaSzam;
            string uzenet = "";
            string muszer = "";
            bool kilep = false;

            while (true)
            {
                Console.Clear();
                Console.WriteLine("==========================================");
                Console.WriteLine("            AKNA SEMLEGESÍTÉS             ");
                Console.WriteLine("==========================================");
                double hatekonysag = 0;
                if (lovesek > 0)
                {
                    hatekonysag = 100.0 * talalatok / lovesek;
                }

                Console.WriteLine($"Lövések: {lovesek} | Megmaradt aknák: {maradt} | Hatékonyság: {hatekonysag:0.##}%");
                Console.WriteLine("Parancsok: map (térkép), exit (kilépés)");
                Console.WriteLine("------------------------------------------");

                if (uzenet != "") Console.WriteLine(uzenet);
                if (muszer != "")
                {
                    Console.WriteLine("Keresőműszer:");
                    Console.Write(muszer);
                }
                Console.WriteLine("------------------------------------------");

                if (maradt == 0)
                {
                    Console.WriteLine("Gratulálok! Minden akna semlegesítve, nyertél!");
                    break;
                }

                int celOszlop = -1;
                while (true)
                {
                    Console.Write($"Lövés oszlopa (1-{oszlopok}): ");
                    string be = Console.ReadLine().Trim().ToLower();
                    if (be == "exit")
                    {
                        Console.WriteLine("Kilépett a játékból.");
                        kilep = true;
                        break;
                    }
                    if (be == "map")
                    {
                        PalyaKiir(palya, sorok, oszlopok);
                        Console.Clear();
                        Console.WriteLine("==========================================");
                        Console.WriteLine("            AKNA SEMLEGESÍTÉS             ");
                        Console.WriteLine("==========================================");
                        Console.WriteLine($"Lövések: {lovesek} | Megmaradt aknák: {maradt} | Hatékonyság: {hatekonysag:0.##}%");
                        Console.WriteLine("Parancsok: map (térkép), exit (kilépés)");
                        Console.WriteLine("------------------------------------------");
                        if (uzenet != "") Console.WriteLine(uzenet);
                        if (muszer != "")
                        {
                            Console.WriteLine("Keresőműszer:");
                            Console.Write(muszer);
                        }
                        Console.WriteLine("------------------------------------------");
                        continue;
                    }
                    if (!int.TryParse(be, out int szam))
                    {
                        Console.WriteLine("Hibás érték!");
                        continue;
                    }

                    if (szam >= 1 && szam <= oszlopok)
                    {
                        celOszlop = szam;
                        break;
                    }
                    Console.WriteLine("Hibás oszlop!");
                }
                if (kilep) break;

                int celSor = -1;
                while (true)
                {
                    Console.Write($"Lövés sora (1-{sorok}): ");
                    string be = Console.ReadLine().Trim().ToLower();
                    if (be == "exit")
                    {
                        Console.WriteLine("Kilépett a játékból.");
                        kilep = true;
                        break;
                    }
                    if (be == "map")
                    {
                        PalyaKiir(palya, sorok, oszlopok);
                        Console.Clear();
                        Console.WriteLine("==========================================");
                        Console.WriteLine("            AKNA SEMLEGESÍTÉS             ");
                        Console.WriteLine("==========================================");
                        Console.WriteLine($"Lövések: {lovesek} | Megmaradt aknák: {maradt} | Hatékonyság: {hatekonysag:0.##}%");
                        Console.WriteLine("Parancsok: map (térkép), exit (kilépés)");
                        Console.WriteLine("------------------------------------------");
                        if (uzenet != "") Console.WriteLine(uzenet);
                        if (muszer != "")
                        {
                            Console.WriteLine("Keresőműszer:");
                            Console.Write(muszer);
                        }
                        Console.WriteLine("------------------------------------------");
                        continue;
                    }
                    if (!int.TryParse(be, out int szam))
                    {
                        Console.WriteLine("Hibás érték!");
                        continue;
                    }
                    if (szam >= 1 && szam <= sorok)
                    {
                        celSor = szam;
                        break;
                    }
                    Console.WriteLine("Hibás sor!");
                }
                if (kilep) break;

                lovesek++;
                int x = celOszlop - 1;
                int y = celSor - 1;
                muszer = "";

                if (palya[y, x] == 1)
                {
                    palya[y, x] = 2;
                    talalatok++;
                    maradt--;
                    uzenet = $"[TALÁLAT] ({celOszlop}; {celSor}) - Akna semlegesítve!";
                }
                else if (palya[y, x] == 2)
                {
                    uzenet = $"[FIGYELEM] ({celOszlop}; {celSor}) - Ezt az aknát már eltaláltad!";
                }
                else
                {
                    if (palya[y, x] == 0) palya[y, x] = 3;
                    uzenet = $"[MELLÉ] ({celOszlop}; {celSor}) - Üres mező.";

                    string jelzesek = "";
                    if (y - 1 >= 0 && palya[y - 1, x] == 1) jelzesek += "  - Akna északra\n";
                    if (y + 1 < sorok && palya[y + 1, x] == 1) jelzesek += "  - Akna délre\n";
                    if (x + 1 < oszlopok && palya[y, x + 1] == 1) jelzesek += "  - Akna keletre\n";
                    if (x - 1 >= 0 && palya[y, x - 1] == 1) jelzesek += "  - Akna nyugatra\n";
                    if (y - 1 >= 0 && x + 1 < oszlopok && palya[y - 1, x + 1] == 1) jelzesek += "  - Akna északkeletre\n";
                    if (y - 1 >= 0 && x - 1 >= 0 && palya[y - 1, x - 1] == 1) jelzesek += "  - Akna északnyugatra\n";
                    if (y + 1 < sorok && x + 1 < oszlopok && palya[y + 1, x + 1] == 1) jelzesek += "  - Akna délkeletre\n";
                    if (y + 1 < sorok && x - 1 >= 0 && palya[y + 1, x - 1] == 1) jelzesek += "  - Akna délnyugatra\n";

                    if (jelzesek == "") muszer = "  - A vizsgált mezőkön nincs akna\n";
                    else muszer = jelzesek;
                }
            }
        }

        static void PalyaKiir(int[,] palya, int sorok, int oszlopok)
        {
            Console.Clear();
            Console.WriteLine();
            Console.Write("     ");
            for (int j = 1; j <= oszlopok; j++)
            {
                Console.Write(j.ToString().PadLeft(2) + " ");
            }
            Console.WriteLine();

            for (int i = 0; i < sorok; i++)
            {
                Console.Write((i + 1).ToString().PadLeft(2) + " | ");
                for (int j = 0; j < oszlopok; j++)
                {
                    if (palya[i, j] == 2) Console.Write(" X ");
                    else if (palya[i, j] == 3) Console.Write(" o ");
                    else Console.Write(" . ");
                }
                Console.WriteLine();
            }

            Console.WriteLine(" \nJelölések:  . érintetlen   o mellélövés   X találat");
            Console.WriteLine("Nyomj meg egy gombot a folytatáshoz...");
            Console.ReadKey();
        }
    }
}