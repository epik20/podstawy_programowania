Console.Write("Podaj liczbę: ");
int liczba = int.Parse(Console.ReadLine());

int suma = 0;
int ilosc = 0;

while (liczba > 0)
{
    int cyfra = liczba % 10;

    suma = suma + cyfra;
    ilosc++;

    liczba = liczba / 10;
}

Console.WriteLine("Liczba cyfr: " + ilosc);
Console.WriteLine("Suma cyfr: " + suma);