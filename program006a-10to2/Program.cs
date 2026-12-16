using System;

class Program
{
    static void Main()
    {
        // ==========================================================
        // ČÁST 1: GENERÁTOR
        // ==========================================================
        Console.WriteLine("***********************************");
        Console.WriteLine("************ Binárka **************");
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
        // ČÁST 2: maximum, minimum a pozice všech výskytů
        // ==========================================================

        int maximum = cisla[0];
        int minimum = cisla[0];

        for (int i = 1; i < cisla.Length; i++)
        {
            if (cisla[i] > maximum) maximum = cisla[i];
            if (cisla[i] < minimum) minimum = cisla[i];
        }

        int[] poziceMaxim = NajdiPozice(cisla, maximum);
        int[] poziceMinim = NajdiPozice(cisla, minimum);

        Console.WriteLine();
        Console.WriteLine("=============================");
        VypisVyskyty("Maximum", maximum, poziceMaxim);
        VypisVyskyty("Minimum", minimum, poziceMinim);
        Console.WriteLine("=============================");

        // ==========================================================
        // ČÁST 3: převod maxima do binární soustavy (dělení dvěma)
        // ==========================================================

        Console.WriteLine();
        Console.WriteLine("=============================");
        Console.WriteLine($"Převod maxima ({maximum}) do binární soustavy:");

        if (maximum < 0)
        {
            // zbytek po dělení záporného čísla je v C# záporný, postup by nedával smysl
            Console.WriteLine("Záporné číslo se tímto postupem nepřevádí.");
        }
        else if (maximum == 0)
        {
            // cyklus níže by se pro 0 vůbec neprovedl, proto zvláštní případ
            Console.WriteLine("Binární zápis: 0");
        }
        else
        {
            int pomocna = maximum;      // pracujeme s kopií, maximum zůstane zachováno
            int[] zbytky = new int[32]; // int má 32 bitů, kladné číslo nejvýš 31
            int pocetBitu = 0;

            while (pomocna > 0)
            {
                zbytky[pocetBitu] = pomocna % 2; // další bit (od nejnižšího)
                pomocna = pomocna / 2;           // odloučíme ho
                pocetBitu++;
            }

            // první zbytek je nejnižší bit, patří úplně vpravo -> čteme pozpátku
            Console.Write("Binární zápis: ");
            for (int i = pocetBitu - 1; i >= 0; i--)
            {
                Console.Write(zbytky[i]);
            }
            Console.WriteLine();
        }

        Console.WriteLine("=============================");
    }

    // Vrátí pole indexů všech prvků rovných hledané hodnotě.
    static int[] NajdiPozice(int[] pole, int hledana)
    {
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
}