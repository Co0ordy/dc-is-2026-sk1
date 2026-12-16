string again = "a";

while (again.ToLower() == "a")
{
    Console.Clear();
    Console.WriteLine("********************************");
    Console.WriteLine("***** Vykreslení obdélníku *****");
    Console.WriteLine("********************************");
    Console.WriteLine("************ Cordy *************");
    Console.WriteLine("********************************");
    Console.WriteLine();

    // 1. Bezpečné načtení výšky s kontrolou na kladnou hodnotu
    Console.Write("Zadejte velikost obrazce (přirozené číslo): ");
    int size;
    while (!int.TryParse(Console.ReadLine(), out size) || size <= 0)
    {
        Console.Write("Velikost musí být celé kladné číslo větší než 0. Zadejte znovu: ");
    }

    Console.WriteLine();
    Console.WriteLine($"Vykresluji obrazec o rozměrech {size} × {size}:");
    Console.WriteLine();

    // 2. Jádro algoritmu: Vnořený cyklus pro 2D rastr
    // Vnější cyklus: i jde od 1 do zadané velikosti
    for (int i = 1; i <= size; i++)
    {
        // Vnitřní cyklus: j se zastaví na hodnotě aktuálního řádku i!
        for (int j = 1; j <= i; j++)
        {
            Console.Write("* ");
        }
        Console.WriteLine(); // Odřádkování
    }

    // 3. Dotaz na opakování
    Console.WriteLine();
    Console.Write("Pro opakování programu stiskněte 'a' a potvrďte Enterem: ");
    again = Console.ReadLine() ?? "";
}