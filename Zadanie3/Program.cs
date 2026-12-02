List<string> plecak = new List<string>()
{
    "Miecz",
    "Mikstura",
    "Mapa"
};

Console.WriteLine("Zawartość plecaka:");

foreach (string przedmiot in plecak)
{
    Console.WriteLine(przedmiot);
}

Console.WriteLine($"Liczba przedmiotów: {plecak.Count}");

string nowyPrzedmiot;

while (true)
{
    Console.Write("Podaj nazwę nowego przedmiotu: ");
    nowyPrzedmiot = (Console.ReadLine() ?? "").Trim();

    if (string.IsNullOrWhiteSpace(nowyPrzedmiot))
    {
        Console.WriteLine("Nazwa nie może być pusta.");
        continue;
    }

    break;
}

plecak.Add(nowyPrzedmiot);

string usuwanyPrzedmiot;

while (true)
{
    Console.Write("Podaj nazwę przedmiotu do usunięcia: ");
    usuwanyPrzedmiot = (Console.ReadLine() ?? "").Trim();

    if (string.IsNullOrWhiteSpace(usuwanyPrzedmiot))
    {
        Console.WriteLine("Nazwa nie może być pusta.");
        continue;
    }

    break;
}

bool czyUsunieto = plecak.Remove(usuwanyPrzedmiot);

if (czyUsunieto)
{
    Console.WriteLine("Przedmiot został usunięty.");
}
else
{
    Console.WriteLine("Nie znaleziono przedmiotu.");
}

Console.WriteLine("Aktualna zawartość plecaka:");

foreach (string przedmiot in plecak)
{
    Console.WriteLine(przedmiot);
}

Console.WriteLine($"Liczba przedmiotów: {plecak.Count}");
