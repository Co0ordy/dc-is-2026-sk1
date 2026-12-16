using System;

class Program
{
    static void Main()
    {
        // ==========================================================
        // ČÁST 1: GENERÁTOR
        // (tuhle část uložte jako základ: program000b-generator)
        // ==========================================================

        // 1) Vstupy od uživatele
        Console.Write("Počet čísel: ");
        int pocet = int.Parse(Console.ReadLine()!);

        Console.Write("Dolní mez: ");
        int dolniMez = int.Parse(Console.ReadLine()!);

        Console.Write("Horní mez: ");
        int horniMez = int.Parse(Console.ReadLine()!);

        // Kontrola vstupů: aby program nespadl na nesmyslných hodnotách
        if (pocet <= 0 || dolniMez > horniMez)
        {
            Console.WriteLine("Špatné vstupy: počet musí být větší než 0 a dolní mez nesmí být větší než horní.");
            return;
        }

        // 2) Generování čísel do pole
        Random nahoda = new Random();
        int[] cisla = new int[pocet];

        for (int i = 0; i < pocet; i++)
        {
            // Next(a, b) vrací číslo od a do b-1, proto horniMez + 1
            cisla[i] = nahoda.Next(dolniMez, horniMez + 1);
        }

        // 3) Výpis čísel
        Console.WriteLine();
        Console.WriteLine("Vygenerovaná čísla:");
        foreach (int cislo in cisla)
        {
            Console.Write($"{cislo} ");
        }
        Console.WriteLine();

        // ==========================================================
        // ČÁST 2: kladná / záporná / nulová a sudá / lichá
        // ==========================================================

        int kladna = 0;
        int zaporna = 0;
        int nulova = 0;
        int suda = 0;
        int licha = 0;

        foreach (int cislo in cisla)
        {
            // znaménko: každé číslo spadne právě do jedné přihrádky
            if (cislo > 0)
            {
                kladna++;
            }
            else if (cislo < 0)
            {
                zaporna++;
            }
            else
            {
                nulova++;
            }

            // parita: zbytek po dělení dvěma
            // pozor: v C# je -3 % 2 rovno -1, proto se ptáme na == 0 a ne na == 1
            if (cislo % 2 == 0)
            {
                suda++;
            }
            else
            {
                licha++;
            }
        }

        Console.WriteLine();
        Console.WriteLine($"Kladných: {kladna}");
        Console.WriteLine($"Záporných: {zaporna}");
        Console.WriteLine($"Nulových: {nulova}");
        Console.WriteLine($"Sudých: {suda}");
        Console.WriteLine($"Lichých: {licha}");
    }
}