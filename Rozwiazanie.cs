using System;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;

namespace Math;

public class ZadanieOdpowiedz
{
    public string Polecenie { get; set; } = string.Empty;
    public string Podpowiedz { get; set; } = string.Empty;
    public string Rozwiazanie { get; set; } = string.Empty;
    public string SciezkaZdjecia { get; set; } = string.Empty;
    public int PoziomTrudnosci { get; set; }
    public ZadanieOdpowiedz(string rozwiazanie, string podpowiedz, string polecenie, string sciezka, int poziom)
    {
        Polecenie = polecenie;
        Podpowiedz = podpowiedz;
        Rozwiazanie = rozwiazanie;
        SciezkaZdjecia = sciezka;
        PoziomTrudnosci = poziom;
    }

    public void ZamienNaHtml()
    {
        ZamienUlamki();
    }

    private void ZamienUlamki()
    {
        Regex ulamekRegex = new(@"#u\d+/\d+u#");

        // Polecenie

        foreach (Match match in ulamekRegex.Matches(Polecenie))
        {
            string ulamek = match.Value.Replace("#u", "").Replace("u#", "");

            string[] licznikMianownik = ulamek.Split("/");

            string licznik = licznikMianownik[0];
            string mianownik = licznikMianownik[1];

            Polecenie = Polecenie.Replace(match.Value,
                        "<math xmlns=\"http://www.w3.org/1998/Math/MathML\">" +
                        "    <mfrac>" +
                        $"        <mn>{licznik}</mn>" +
                        $"        <mn>{mianownik}</mn>" +
                        "    </mfrac>" +
                        "</math>");
        }

        // Rozwiazanie

        foreach (Match match in ulamekRegex.Matches(Rozwiazanie))
        {
            string ulamek = match.Value.Replace("#u", "").Replace("u#", "");

            string[] licznikMianownik = ulamek.Split("/");

            string licznik = licznikMianownik[0];
            string mianownik = licznikMianownik[1];

            Rozwiazanie = Rozwiazanie.Replace(match.Value,
                        "<math xmlns=\"http://www.w3.org/1998/Math/MathML\">" +
                        "    <mfrac>" +
                        $"        <mn>{licznik}</mn>" +
                        $"        <mn>{mianownik}</mn>" +
                        "    </mfrac>" +
                        "</math>");
        }

        //Podpowiedź

        foreach (Match match in ulamekRegex.Matches(Podpowiedz))
        {
            string ulamek = match.Value.Replace("#u", "").Replace("u#", "");

            string[] licznikMianownik = ulamek.Split("/");

            string licznik = licznikMianownik[0];
            string mianownik = licznikMianownik[1];

            Podpowiedz = Podpowiedz.Replace(match.Value,
                        "<math xmlns=\"http://www.w3.org/1998/Math/MathML\">" +
                        "    <mfrac>" +
                        $"        <mn>{licznik}</mn>" +
                        $"        <mn>{mianownik}</mn>" +
                        "    </mfrac>" +
                        "</math>");
        }
    }
}
