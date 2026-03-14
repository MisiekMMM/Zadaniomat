
namespace Math;

public class Ulamek
{
    public int Licznik { get; }
    public int Mianownik { get; }

    public Ulamek(int licznik, int mianownik)
    {
        if (mianownik == 0) throw new DivideByZeroException();
        int nwd = NWD(licznik, mianownik);
        Licznik = licznik / nwd;
        Mianownik = mianownik / nwd;
    }

    public static Ulamek operator +(Ulamek a, Ulamek b)
    {
        int licznik = a.Licznik * b.Mianownik + b.Licznik * a.Mianownik;
        int mianownik = a.Mianownik * b.Mianownik;
        return new Ulamek(licznik, mianownik);
    }

    public static Ulamek operator -(Ulamek a, Ulamek b)
    {
        int licznik = a.Licznik * b.Mianownik - b.Licznik * a.Mianownik;
        int mianownik = a.Mianownik * b.Mianownik;
        return new Ulamek(licznik, mianownik);
    }

    public static Ulamek operator *(Ulamek a, Ulamek b)
        => new Ulamek(a.Licznik * b.Licznik, a.Mianownik * b.Mianownik);

    public static Ulamek operator /(Ulamek a, Ulamek b)
        => new Ulamek(a.Licznik * b.Mianownik, a.Mianownik * b.Licznik);

    public override string ToString() => $"#u{Licznik}/{Mianownik}u#";

    private static int NWD(int a, int b) => b == 0 ? a : NWD(b, a % b);
}