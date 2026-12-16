string again = "a";

// Řídící cyklus programu
while (again.ToLower() == "a")
{
    Console.Clear();

    // Hlavička programu
    Console.WriteLine("*************************************************");
    Console.WriteLine("******* Stupně vítězů - Bubble sort (DESC) ******");
    Console.WriteLine("*************************************************");
    Console.WriteLine("******************* Cooordy *********************");
    Console.WriteLine("*************************************************");
    Console.WriteLine();
    Console.WriteLine();

    // 1. Načtení počtu generovaných čísel
    Console.Write("Zadejte počet generovaných čísel (přirozené číslo): ");
    int n;
    while (!int.TryParse(Console.ReadLine(), out n) || n <= 0)
    {
        Console.Write("Nezadali jste přirozené číslo. Zadejte počet čísel znovu: ");
    }

    // 2. Načtení dolní meze
    Console.Write("Zadejte dolní mez (celé číslo): ");
    int lowerBound;
    while (!int.TryParse(Console.ReadLine(), out lowerBound))
    {
        Console.Write("Nezadali jste celé číslo. Zadejte dolní mez znovu: ");
    }

    // 3. Načtení horní meze
    Console.Write("Zadejte horní mez (celé číslo větší nebo rovno hodnotě dolní meze): ");
    int upperBound;
    while (!int.TryParse(Console.ReadLine(), out upperBound) || upperBound < lowerBound)
    {
        Console.Write("Nezadali jste celé číslo větší nebo rovno hodnotě dolní meze. Zadejte horní mez znovu: ");
    }

    // Rekapitulace vstupních hodnot
    Console.WriteLine();
    Console.WriteLine("=================================================");
    Console.WriteLine($"Počet čísel: {n}; Dolní mez: {lowerBound}; Horní mez: {upperBound};");
    Console.WriteLine("=================================================");
    Console.WriteLine();

    // Deklarace pole a generování náhodných čísel
    int[] myRandNumbs = new int[n];
    Random myRandNumb = new Random();

    Console.WriteLine("Vygenerovaná pseudonáhodná čísla: ");
    for (int i = 0; i < myRandNumbs.Length; i++)
    {
        myRandNumbs[i] = myRandNumb.Next(lowerBound, upperBound + 1);
        Console.Write($"{myRandNumbs[i]}; ");
    }

    // =========================================================================
    // Řazení pole algoritmem Bubble sort (SESTUPNĚ)
    // =========================================================================
    for (int i = 0; i < n - 1; i++)
    {
        for (int j = 0; j < n - 1 - i; j++)
        {
            // Sestupné řazení: pokud je levý prvek MENŠÍ než pravý, prohodíme je
            if (myRandNumbs[j] < myRandNumbs[j + 1])
            {
                int tmp = myRandNumbs[j + 1];
                myRandNumbs[j + 1] = myRandNumbs[j];
                myRandNumbs[j] = tmp;
            }
        }
    }

    // Výpis sestupně seřazeného pole
    Console.WriteLine();
    Console.WriteLine();
    Console.WriteLine("=================================================");
    Console.WriteLine("Seřazená čísla (sestupně od největšího):");
    for (int i = 0; i < n; i++)
    {
        Console.Write($"{myRandNumbs[i]}; ");
    }
    Console.WriteLine();
    Console.WriteLine("=================================================");

    // =========================================================================
    // Získání unikátních hodnot ze seřazeného pole (bez duplicit)
    // =========================================================================
    int[] uniqueNumbers = new int[n];
    uniqueNumbers[0] = myRandNumbs[0];
    int uniqueCount = 1;

    for (int i = 1; i < n; i++)
    {
        if (myRandNumbs[i] != myRandNumbs[i - 1])
        {
            uniqueNumbers[uniqueCount] = myRandNumbs[i];
            uniqueCount++;
        }
    }

    Console.WriteLine();
    Console.WriteLine($"Unikátní hodnoty bez duplicit (celkem {uniqueCount}):");
    for (int i = 0; i < uniqueCount; i++)
    {
        Console.Write($"{uniqueNumbers[i]}; ");
    }
    Console.WriteLine();
    Console.WriteLine("=================================================");
    Console.WriteLine();

    // =========================================================================
    // Výběr tří libovolných unikátních míst (stupňů vítězů) uživatelem
    // =========================================================================
    int[] places = new int[3]; // Pole pro uložení 3 zvolených umístění

    for (int i = 0; i < 3; i++)
    {
        Console.Write($"Zadejte {i + 1}. požadované umístění (celé číslo od 1 do {uniqueCount}): ");
        while (!int.TryParse(Console.ReadLine(), out places[i]) || places[i] < 1 || places[i] > uniqueCount)
        {
            Console.Write($"Neplatné umístění. Zadejte číslo v rozsahu 1 až {uniqueCount}: ");
        }
    }

    // Výpis výsledných stupňů vítězů
    Console.WriteLine();
    Console.WriteLine("=================================================");
    Console.WriteLine("Stupně vítězů (unikátní pořadí):");
    for (int i = 0; i < 3; i++)
    {
        int selectedPlace = places[i];
        int valueAtPlace = uniqueNumbers[selectedPlace - 1]; // Převod místa (od 1) na index (od 0)
        Console.WriteLine($"{selectedPlace}. místo: {valueAtPlace}");
    }
    Console.WriteLine("=================================================");

    // Dotaz směrem k uživateli na opakování
    Console.WriteLine();
    Console.WriteLine("Pro opakování programu stiskněte klávesu a. Následně potvrďte klávesou Enter.");
    Console.WriteLine("Jakoukoli jinou klávesou program ukončíte.");
    Console.WriteLine();
    Console.Write("Chcete program spustit znovu? ");
    again = Console.ReadLine() ?? "";
}