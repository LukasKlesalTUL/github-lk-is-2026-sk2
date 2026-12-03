Console.Clear();
string again = "a";
// .ToLower() převede vstup na malá písmena, takže program bude pokračovat při zadávání "a" tak i "A"
while (again.ToLower() == "a")
{
    Console.WriteLine();
    Console.Clear();
    Console.WriteLine("******************************************");
    Console.WriteLine("**** Generátor - Fibonacciho posloupnost *");
    Console.WriteLine("******************************************");
    Console.WriteLine("************** Lukáš Klesal ***************");
    Console.WriteLine("******************************************");
    Console.WriteLine("******************************************");

    // Vstup pro počet generovaných čísel
    Console.Write("Zadejte počet generovaných (kladné celé číslo): ");
    int n;
    while (!int.TryParse(Console.ReadLine(), out n) || n <= 0)
    {
        Console.Write("Nezadali jste celé kladné celé číslo! Zadejte počet čísel znovu: ");
    }

    // Vstup pro dolní mez
    Console.Write("Zadejte dolní mez (celé číslo): ");
    int lowerBound;
    while (!int.TryParse(Console.ReadLine(), out lowerBound))
    {
        Console.Write("Nezadali jste celé číslo! Zadejte dolní mez znovu: ");
    }

    // Vstup pro horní mez
    Console.Write("Zadejte horní mez (celé číslo větší nebo rovno hodnotě pro dolní mez): ");
    int upperBound;
    while (!int.TryParse(Console.ReadLine(), out upperBound) || upperBound < lowerBound)
    {
        Console.Write("Nezadali jste celé číslo nebo je horní mez menší než dolní mez! Zadejte horní mez znovu: ");
    }

    // Rekapitulace zadaných hodnot
    Console.WriteLine();
    Console.WriteLine("==================================");
    Console.WriteLine($"Počet generovaných čísel: {n}; Dolní mez: {lowerBound}; Horní mez: {upperBound}");
    Console.WriteLine("==================================");
    Console.WriteLine();

    // Deklarace pole a generování náhodných čísel
    int[] myRandNumbs = new int[n];
    Random myRandNumb = new Random();

    Console.WriteLine("Generovaná čísla:");
    for (int i = 0; i < myRandNumbs.Length; i++)
    {
        myRandNumbs[i] = myRandNumb.Next(lowerBound, upperBound + 1);
        Console.Write($"{myRandNumbs[i]}; ");
    }

    // Jádro konkrétního algoritmu

    // Hledání maxima, minima a jejich umístění
    int max = myRandNumbs[0];
    int min = myRandNumbs[0];
    int posMax = 0;
    int posMin = 0;

    for (int i = 1; i < n; i++)
    {
        if (myRandNumbs[i] > max)
        {
            max = myRandNumbs[i];
            posMax = i;
        }

        if (myRandNumbs[i] < min)
        {
            min = myRandNumbs[i];
            posMin = i;
        }
    }

    Console.WriteLine();
    Console.WriteLine("==============================================");
    Console.WriteLine($"Maximum: {max}");
    Console.WriteLine($"Pozice prvního maxima: {posMax}");
    Console.WriteLine($"Minimum: {min}");
    Console.WriteLine($"Pozice prvního minima: {posMin}");
    Console.WriteLine("==============================================");
    Console.WriteLine();
    
    // Výpočet a výpis Fibonacciho posloupnosti podle hodnoty max (hodnota max zůstává nezměněna)
    Console.WriteLine("=============================");
    if (max <= 0)
    {
        Console.WriteLine($"Pro nekladný počet prvků ({max}) nelze Fibonacciho posloupnost vygenerovat.");
    }
    else if (max == 1)
    {
        Console.WriteLine($"Fibonacciho posloupnost (počet prvků: {max}):");
        Console.WriteLine("0");
    }
    else
    {
        // Ošetření přetečení pro datový typ ulong (zvládne maximálně 94 členů)
        int limit = max;
        if (limit > 94)
        {
            Console.WriteLine($"Upozornění: Maximum ({max}) přesahuje rozsah typu ulong. Vypisuji prvních 94 členů.");
            limit = 94;
        }

        Console.WriteLine($"Fibonacciho posloupnost (počet prvků: {limit}):");

        ulong a = 0;
        ulong b = 1;

        Console.Write($"{a}, {b}");

        for (int i = 2; i < limit; i++)
        {
            ulong next = a + b;
            Console.Write($", {next}");
            a = b;
            b = next;
        }
        Console.WriteLine();
    }
    Console.WriteLine("=============================");

    // Konec jádra konkrétního algoritmu

    // Dotaz směrem k uživateli na opakování
    Console.WriteLine();
    Console.WriteLine();
    Console.WriteLine("Pro opakování programu stiskněte klávesu a. Následně potvrďte klávesou Enter. ");
    Console.WriteLine("Jakokouli jinou klávesou program ukončíte.");
    Console.WriteLine();
    Console.Write("Chcete program spustit znovu? ");
    again = Console.ReadLine() ?? "";
}