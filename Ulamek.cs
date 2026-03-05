using System;

namespace Math;

public class Ulamek
{
    public int licznik { get; set; }
    public int mianownik { get; set; }

    public Ulamek(int licznik, int mianownik)
    {
        this.licznik = licznik;
        this.mianownik = mianownik;
    }

    public void Skroc()
    {
        int nwd = Nwd(licznik, mianownik);

        licznik /= nwd;
        mianownik /= nwd;
    }

    int Nwd(int a, int b)
    {
        while (a * b != 0)
        {
            if (a > b)
            {
                a %= b;
            }
            else
            {
                b %= a;
            }
        }

        if (a > b)
        {
            return a;
        }
        else
        {
            return b;
        }
    }
}