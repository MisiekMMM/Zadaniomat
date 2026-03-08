using System;
using System.Runtime.CompilerServices;

namespace Math;

public class ZadanieOdpowiedz
{
    public string Polecenie { get; set; } = string.Empty;
    public string Podpowiedz { get; set; } = string.Empty;
    public string Rozwiazanie { get; set; } = string.Empty;
    public string SciezkaZdjecia { get; set; } = string.Empty;
    public ZadanieOdpowiedz(string rozwiazanie, string podpowiedz, string polecenie, string sciezka)
    {
        Polecenie = polecenie;
        Podpowiedz = podpowiedz;
        Rozwiazanie = rozwiazanie;
        SciezkaZdjecia = sciezka;
    }
}