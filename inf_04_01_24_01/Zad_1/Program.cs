/*
**********************************************
nazwa funkcji: getGender
opis funkcji: funkcja określająca płeć (K/M) na podstawie numeru PESEL
parametry: pesel - numer pesel zapisany jako ciąg znaków
zwracany typ i opis: boolean, płeć (K = kobieta, M = mężczyzna)
autor: Adam P.
***********************************************
*/
char getGender(string pesel)
{
    if (int.Parse(pesel[9].ToString()) % 2 == 0) return 'K';
    return 'M';
}

bool checkIsCorrect(string pesel)
{
    int a = 1;
    int s = 0;

    for (int i = 0; i < pesel.Length - 1; i++)
    {
        s += a * int.Parse(pesel[i].ToString());
        a += a == 3 ? 4 : 2;
        a %= 10;
    }

    int m = s % 10;
    int r = m == 0 ? 0 : 10 - m;

    return r == int.Parse(pesel[10].ToString());
}

string pesel = "00000000000";

do
{
    Console.WriteLine("Podaj numer PESEL: ");
    pesel = Console.ReadLine() ?? "";
} while (pesel.Length != 11 && pesel.All(char.IsDigit));

Console.WriteLine(getGender(pesel) == 'M' ? "Mężczyzna" : "Kobieta");
Console.WriteLine(checkIsCorrect(pesel) ? "Zgodność sumy kontrolnej" : "Niezgodność sumy kontrolnej");