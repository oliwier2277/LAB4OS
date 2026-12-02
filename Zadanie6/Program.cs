int[,] mapa =
{
    { 5, 0, 12, 3 },
    { 8, 15, 2, 0 },
    { 4, 7, 20, 6 }
};

int liczbaWierszy = mapa.GetLength(0);
int liczbaKolumn = mapa.GetLength(1);

int suma = 0;
int maksimum = mapa[0, 0];

int wierszMaksimum = 0;
int kolumnaMaksimum = 0;

Console.WriteLine("Mapa złota:");

for (int i = 0; i < liczbaWierszy; i++)
{
    for (int j = 0; j < liczbaKolumn; j++)
    {
        Console.Write($"{mapa[i, j],4}");

        suma += mapa[i, j];

        if (mapa[i, j] > maksimum)
        {
            maksimum = mapa[i, j];
            wierszMaksimum = i;
            kolumnaMaksimum = j;
        }
    }

    Console.WriteLine();
}

Console.WriteLine($"Liczba wierszy: {liczbaWierszy}");
Console.WriteLine($"Liczba kolumn: {liczbaKolumn}");
Console.WriteLine($"Łączna ilość złota: {suma}");
Console.WriteLine($"Największa wartość: {maksimum}");
Console.WriteLine($"Indeks wiersza: {wierszMaksimum}");
Console.WriteLine($"Indeks kolumny: {kolumnaMaksimum}");
