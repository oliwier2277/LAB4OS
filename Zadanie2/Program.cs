Dictionary<string, int> cennik = new Dictionary<string, int>()
{
    { "Miecz", 100 },
    { "Tarcza", 75 },
    { "Mikstura", 20 }
};

Console.WriteLine("Aktualny cennik:");

foreach (KeyValuePair<string, int> przedmiot in cennik)
{
    Console.WriteLine($"{przedmiot.Key} - {przedmiot.Value} złota");
}

string nowaNazwa;

while (true)
{
    Console.Write("Podaj nazwę nowego przedmiotu: ");
    nowaNazwa = (Console.ReadLine() ?? "").Trim();

    if (string.IsNullOrWhiteSpace(nowaNazwa))
    {
        Console.WriteLine("Nazwa nie może być pusta.");
        continue;
    }

    if (cennik.ContainsKey(nowaNazwa))
    {
        Console.WriteLine("Ten przedmiot już istnieje.");
        continue;
    }

    break;
}

int cena;

while (true)
{
    Console.Write("Podaj cenę przedmiotu: ");

    if (!int.TryParse(Console.ReadLine(), out cena))
    {
        Console.WriteLine("Podaj liczbę całkowitą.");
        continue;
    }

    if (cena < 0)
    {
        Console.WriteLine("Cena nie może być ujemna.");
        continue;
    }

    break;
}

cennik.Add(nowaNazwa, cena);

Console.WriteLine("Dodano nowy przedmiot.");

string szukanaNazwa;

while (true)
{
    Console.Write("Podaj nazwę szukanego przedmiotu: ");
    szukanaNazwa = (Console.ReadLine() ?? "").Trim();

    if (string.IsNullOrWhiteSpace(szukanaNazwa))
    {
        Console.WriteLine("Nazwa nie może być pusta.");
        continue;
    }

    break;
}

if (cennik.ContainsKey(szukanaNazwa))
{
    Console.WriteLine($"Cena: {cennik[szukanaNazwa]} złota");
}
else
{
    Console.WriteLine("Nie znaleziono przedmiotu.");
}

Console.WriteLine("Zaktualizowany cennik:");

foreach (KeyValuePair<string, int> przedmiot in cennik)
{
    Console.WriteLine($"{przedmiot.Key} - {przedmiot.Value} złota");
}