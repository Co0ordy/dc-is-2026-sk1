using System;

class Program
{
    static void Main()
    {
        // ==========================================================
        // ČÁST 1: GENERÁTOR (beze změny)
        // ==========================================================

        Console.WriteLine("***********************************");
        Console.WriteLine("********* Presyp hodiny ***********");
        Console.WriteLine("***********************************");
        Console.WriteLine("************* Cordy ***************");
        Console.WriteLine("***********************************");
        Console.WriteLine();

        Console.Write("Počet čísel: ");
        int pocet = int.Parse(Console.ReadLine()!);

        Console.Write("Dolní mez: ");
        int dolniMez = int.Parse(Console.ReadLine()!);

        Console.Write("Horní mez: ");
        int horniMez = int.Parse(Console.ReadLine()!);

        if (pocet <= 0 || dolniMez > horniMez)
        {
            Console.WriteLine("Špatné vstupy: počet musí být větší než 0 a dolní mez nesmí být větší než horní.");
            return;
        }

        Random nahoda = new Random();
        int[] cisla = new int[pocet];

        for (int i = 0; i < pocet; i++)
        {
            cisla[i] = nahoda.Next(dolniMez, horniMez + 1);
        }

        Console.WriteLine();
        Console.WriteLine("Vygenerovaná čísla:");
        foreach (int cislo in cisla)
        {
            Console.Write($"{cislo} ");
        }
        Console.WriteLine();

        // ==========================================================
        // ČÁST 2: maximum, minimum a všechny jejich výskyty
        // ==========================================================

        // 1. průchod: zjistíme hodnoty
        int maximum = cisla[0];
        int minimum = cisla[0];

        for (int i = 1; i < cisla.Length; i++)
        {
            if (cisla[i] > maximum) maximum = cisla[i];
            if (cisla[i] < minimum) minimum = cisla[i];
        }

        // 2. průchod (uvnitř metody): zjistíme pozice všech výskytů
        int[] poziceMaxim = NajdiPozice(cisla, maximum);
        int[] poziceMinim = NajdiPozice(cisla, minimum);

        Console.WriteLine();
        VypisVyskyty("Maximum", maximum, poziceMaxim);
        VypisVyskyty("Minimum", minimum, poziceMinim);

        // ==========================================================
        // ČÁST 3: přesýpací hodiny podle maxima
        // ==========================================================

        Console.WriteLine();
        if (maximum >= 3)
        {
            VykresliHodiny(maximum);
        }
        else
        {
            Console.WriteLine("Maximum je menší než 3, obrazec se nevykreslí.");
        }
    }

    // Vrátí pole indexů všech prvků rovných hledané hodnotě.
    // První výskyt je vždy pozice[0], počet výskytů je pozice.Length.
    static int[] NajdiPozice(int[] pole, int hledana)
    {
        // nejdřív spočítat, aby se vědělo, jak velké pole pozic vytvořit
        int pocet = 0;
        foreach (int c in pole)
        {
            if (c == hledana) pocet++;
        }

        int[] pozice = new int[pocet];
        int k = 0;
        for (int i = 0; i < pole.Length; i++)
        {
            if (pole[i] == hledana)
            {
                pozice[k] = i;
                k++;
            }
        }
        return pozice;
    }

    static void VypisVyskyty(string nazev, int hodnota, int[] pozice)
    {
        Console.WriteLine($"{nazev}: {hodnota}");

        if (pozice.Length > 1)
        {
            Console.WriteLine($"  počet výskytů: {pozice.Length}");
            Console.WriteLine($"  pozice (index od 0): {string.Join(", ", pozice)}");
        }
        else
        {
            Console.WriteLine($"  pozice (index od 0): {pozice[0]}");
        }
    }

    static void VykresliHodiny(int velikost)
    {
        ConsoleColor[] barvy =
        {
            ConsoleColor.Red,
            ConsoleColor.Yellow,
            ConsoleColor.Green,
            ConsoleColor.Cyan,
            ConsoleColor.Magenta
        };

        int radek = 0; // kolikátý řádek se právě kreslí (pro střídání barev)

        // Horní půlka: od plné šířky k nejužšímu místu
        // počet řádků = (M + 1) / 2 (celočíselně), u lichého M včetně prostředního řádku
        for (int r = 0; r < (velikost + 1) / 2; r++)
        {
            VykresliRadek(r, velikost - 2 * r, barvy[radek % barvy.Length]);
            radek++;
        }

        // Spodní půlka: totéž pozpátku, od nejužšího místa zpět k plné šířce
        // počet řádků = M / 2 (celočíselně); prostřední řádek lichého M se nezdvojuje
        for (int r = velikost / 2 - 1; r >= 0; r--)
        {
            VykresliRadek(r, velikost - 2 * r, barvy[radek % barvy.Length]);
            radek++;
        }

        Console.ResetColor();
    }

    static void VykresliRadek(int mezery, int hvezdy, ConsoleColor barva)
    {
        Console.ForegroundColor = barva;
        Console.WriteLine(new string(' ', mezery) + new string('*', hvezdy));
    }
}
