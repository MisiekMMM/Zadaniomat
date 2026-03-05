using System;

namespace Math;

public class ZadanieOdpowiedz
{
    public string Polecenie { get; set; } = string.Empty;
    public string Podpowiedz { get; set; } = string.Empty;
    public string Rozwiazanie { get; set; } = string.Empty;
    public ZadanieOdpowiedz(string rozwiazanie, string podpowiedz, string polecenie)
    {
        Polecenie = polecenie;
        Podpowiedz = podpowiedz;
        Rozwiazanie = rozwiazanie;
    }
}