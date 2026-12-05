Console.Write("Podaj liczbę: ");
int liczba = int.Parse(Console.ReadLine());

int odwrotna = 0;

while (liczba > 0)
{
    int cyfra = liczba % 10;

    odwrotna = odwrotna * 10 + cyfra;

    liczba = liczba / 10;
}

Console.WriteLine("Liczba odwrotna: " + odwrotna);