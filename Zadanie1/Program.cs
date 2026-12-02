int[] zlotoWTurach = { 5, 12, 0, 8, 15 };

int suma = 0;
int liczbaTurOd10 = 0;

Console.WriteLine($"Liczba tur: {zlotoWTurach.Length}");

Console.WriteLine("Złoto w kolejnych turach:");

for (int i = 0; i < zlotoWTurach.Length; i++)
{
    Console.WriteLine($"Tura {i + 1}: {zlotoWTurach[i]}");
}

foreach (int zloto in zlotoWTurach)
{
    suma += zloto;

    if (zloto >= 10)
    {
        liczbaTurOd10++;
    }
}

double srednia = (double)suma / zlotoWTurach.Length;

Console.WriteLine($"Łączna ilość złota: {suma}");
Console.WriteLine($"Średnia na turę: {srednia:F2}");
Console.WriteLine($"Liczba tur z minimum 10 złota: {liczbaTurOd10}");

Console.WriteLine("Złoto w odwrotnej kolejności:");

for (int i = zlotoWTurach.Length - 1; i >= 0; i--)
{
    Console.Write($"{zlotoWTurach[i]} ");
}

Console.WriteLine();
