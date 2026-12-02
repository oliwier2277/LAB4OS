int[] artefakty = { 104, 208, 315, 421, 512, 630, 745, 890, 950 };

int identyfikator;

while (true)
{
    Console.Write("Podaj identyfikator artefaktu: ");

    if (int.TryParse(Console.ReadLine(), out identyfikator))
    {
        break;
    }

    Console.WriteLine("Podaj poprawną liczbę całkowitą.");
}

int lewy = 0;
int prawy = artefakty.Length - 1;
int znalezionyIndeks = -1;

while (lewy <= prawy)
{
    int srodek = lewy + (prawy - lewy) / 2;

    if (artefakty[srodek] == identyfikator)
    {
        znalezionyIndeks = srodek;
        break;
    }
    else if (artefakty[srodek] < identyfikator)
    {
        lewy = srodek + 1;
    }
    else
    {
        prawy = srodek - 1;
    }
}

if (znalezionyIndeks == -1)
{
    Console.WriteLine("Nie znaleziono artefaktu.");
}
else
{
    Console.WriteLine("Artefakt znaleziony!");
    Console.WriteLine($"Indeks: {znalezionyIndeks}");
}
