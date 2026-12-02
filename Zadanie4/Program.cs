int[] artefakty = { 104, 208, 315, 104, 421, 512, 208, 630 };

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

int pierwszyIndeks = -1;
int liczbaWystapien = 0;

for (int i = 0; i < artefakty.Length; i++)
{
    if (artefakty[i] == identyfikator)
    {
        if (pierwszyIndeks == -1)
        {
            pierwszyIndeks = i;
        }

        liczbaWystapien++;
    }
}

if (pierwszyIndeks == -1)
{
    Console.WriteLine("Nie znaleziono artefaktu.");
}
else
{
    Console.WriteLine("Artefakt znaleziony!");
    Console.WriteLine($"Indeks pierwszego wystąpienia: {pierwszyIndeks}");
    Console.WriteLine($"Liczba wystąpień: {liczbaWystapien}");
}
