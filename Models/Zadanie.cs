using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data;
using System.Net;
using System.Net.Http.Headers;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using NCalc;
namespace Math;

public class Zadanie
{
    [Key]
    public int Id { get; set; }
    public string Temat { get; set; } = String.Empty;
    public int PoziomTrudnosci { get; set; }
    public int IloscImion { get; set; }
    public string Pattern { get; set; } = String.Empty;
    public string Podpowiedz { get; set; } = String.Empty;
    public string Zasady { get; set; } = String.Empty;
    public bool Calkowite { get; set; }
    public string Wzor { get; set; } = string.Empty;
    public string SciezkaZdjecia { get; set; } = string.Empty;

    [NotMapped]
    private string Rozwiazanie { get; set; } = string.Empty;
    [NotMapped]
    private Dictionary<string, double> Zmienne = new();
    [NotMapped]
    private Dictionary<string, Imie> Imiona = new();
    [NotMapped]
    private List<string> ZasadyLista = new();
    [NotMapped]
    private string Polecenie { get; set; } = string.Empty;
    [NotMapped]
    private string Hint { get; set; } = string.Empty;

    public ZadanieOdpowiedz Rozwiaz()
    {
        return new(WydobadzRozwiazanie(), WydobadzPodpowiedz(), WydobadzPolecenie(), SciezkaZdjecia, PoziomTrudnosci);
    }

    private string WydobadzPodpowiedz()
    {
        WyodrebnijImiona();
        WyodrebnijLiczby();

        if (Hint != string.Empty)
        {
            return Hint;
        }

        Hint = Podpowiedz;

        // Zamiana imion w podpowiedzi
        foreach (var item in Imiona)
        {
            Hint = Hint.Replace(item.Key, item.Value.Value);
        }

        //Zamiana liczb w podpowiedzi
        foreach (var item in Zmienne)
        {
            Hint = Hint.Replace(item.Key, item.Value.ToString());
        }


        return Hint;
    }

    private string WydobadzPolecenie()
    {
        WyodrebnijLiczby();

        if (Polecenie != string.Empty)
        {
            return Polecenie;
        }

        WyodrebnijImiona();

        Polecenie = Pattern;

        // Odmiana słów na podstawie płci

        Regex plecRegex = new(@"<\[imie\d+\];.*?;.*?>");

        foreach (Match match in plecRegex.Matches(Polecenie))
        {
            string odmiana = match.Value.Replace("<", "").Replace(">", "");

            List<string> odmianaList = odmiana.Split(";").ToList();

            string imieKey = odmianaList[0];

            string rodzajMeski = odmianaList[1];

            string rodzajZenski = odmianaList[2];

            Imie imie = Imiona[imieKey];

            if (imie.Plec == 'M')
            {
                Polecenie = Polecenie.Replace(match.Value, rodzajMeski);
            }
            else
            {
                Polecenie = Polecenie.Replace(match.Value, rodzajZenski);
            }
        }

        // Zamiana wszystkich imion w poleceniu

        foreach (var item in Imiona)
        {
            Polecenie = Polecenie.Replace(item.Key, item.Value.Value);
        }

        // Zamiana wszystkich liczb w poleceniu
        foreach (var item in Zmienne)
        {
            Polecenie = Polecenie.Replace(item.Key, item.Value.ToString());
        }


        return Polecenie;
    }

    private string WydobadzRozwiazanie()
    {
        WyodrebnijImiona();

        if (Rozwiazanie != String.Empty)
        {
            return Rozwiazanie;
        }
        else
        {

            WyodrebnijLiczby();

            //Rozwiązanie

            Rozwiazanie = Wzor;

            Regex dzialanieRegex = new(@"\{[^{}]*\}");

            foreach (Match matchDzialanie in dzialanieRegex.Matches(Rozwiazanie))
            {
                string dzialanie = matchDzialanie.Value;



                Regex dzialanieLiczbaRegex = new(@"\[(.*?)\]");

                foreach (Match match in dzialanieLiczbaRegex.Matches(Wzor))
                {
                    string liczbaOrg = match.Value;   // np. [liczba0]

                    if (Zmienne.TryGetValue(liczbaOrg, out var value))
                    {
                        dzialanie = dzialanie.Replace(liczbaOrg, value.ToString());

                    }
                }

                var exp = new Expression(dzialanie.Replace("{", "").Replace("}", ""));


                // Funkcja niestandardowa
                exp.EvaluateFunction += (name, args) =>
                {
                    if (name == "Ulamek")
                    {
                        int licznik = Convert.ToInt32(args.Parameters[0].Evaluate());
                        int mianownik = Convert.ToInt32(args.Parameters[1].Evaluate());
                        args.Result = new Ulamek(licznik, mianownik);
                    }
                };

                var result = exp.Evaluate();

                Rozwiazanie = Rozwiazanie.Replace(matchDzialanie.Value.Replace("}", "").Replace("{", ""), result!.ToString()).Replace("{", "").Replace("}", "");
            }

            // Zamiana imion w rozwiązaniu

            foreach (var item in Imiona)
            {
                Rozwiazanie = Rozwiazanie.Replace(item.Key, item.Value.Value);
            }

            return Rozwiazanie;
        }
    }

    private void WyodrebnijLiczby()
    {
        if (Zmienne.Count != 0)
        {
            return;
        }

        //Wyjęcie zasad

        ZasadyLista = Zasady.Split("|").ToList();

        Regex liczbaRegex = new Regex(@"\[liczba\d+\]");

        // Wyjęcie Liczb
        foreach (Match match in liczbaRegex.Matches(Pattern))
        {
            string key = match.Value;
            if (!Zmienne.ContainsKey(key))
            {
                Zmienne[key] = 0;
            }
        }

        //Generator liczb na podstawie zasad

        foreach (string zasada in ZasadyLista)
        {
            Regex rowna = new(@"\[liczba\d+\]=(-?\d+(?:\.\d+)?|\[.*?\])");

            Regex mniejsza = new(@"\[liczba\d+\]<\[liczba\d+\]min\d+");
            Regex wieksza = new(@"\[liczba\d+\]>\[liczba\d+\]max\d+");

            Regex calkowitaLosowa = new(@"^\[.*?\]=CL;(-?\d+|\[.*?\]);(-?\d+|\[.*?\])$");
            Regex losowa = new(@"^\[.*?\]=?L;(-?\d+(?:\.\d+)?|\[.*?\]);(-?\d+(?:\.\d+)?|\[.*?\])$");

            Regex podzielnaPrzez = new(@"^\[.*?\]%(-?\d+(?:\.\d+)?|\[.*?\])%max(-?\d+(?:\.\d+)?|\[.*?\])");

            Random rng = new();

            if (wieksza.IsMatch(zasada))
            {
                List<string> liczby = zasada.Split(">").ToList();

                List<string> liczba1Max = liczby[1].Split("max").ToList();

                string liczba0 = liczby[0];

                string liczba1 = liczba1Max[0];

                int max = int.Parse(liczba1Max[1]);

                int randomNumber = rng.Next((int)Zmienne[liczba1], max);

                Zmienne[liczba0] = randomNumber;
            }
            else if (mniejsza.IsMatch(zasada))
            {
                List<string> liczby = zasada.Split("<").ToList();

                List<string> liczba1Min = liczby[1].Split("min").ToList();

                string liczba0 = liczby[0];

                string liczba1 = liczba1Min[0];

                int min = int.Parse(liczba1Min[1]);

                Zmienne[liczba0] = rng.Next(min, (int)Zmienne[liczba1]);
            }
            else if (calkowitaLosowa.IsMatch(zasada))
            {
                List<string> regulamin = zasada.Split(";").ToList();

                string liczba = regulamin[0].Split("=")[0];

                string minLiczba = regulamin[1];
                string maxLiczba = regulamin[2];

                int min = 0;
                int max = 0;

                if (liczbaRegex.IsMatch(minLiczba))
                {
                    min = (int)Zmienne[minLiczba];
                }
                else
                {
                    min = int.Parse(minLiczba);
                }

                if (liczbaRegex.IsMatch(maxLiczba))
                {
                    max = (int)Zmienne[maxLiczba];
                }
                else
                {
                    max = int.Parse(maxLiczba);
                }

                Zmienne[liczba] = rng.Next(min, max);
            }
            else if (losowa.IsMatch(zasada))
            {
                List<string> regulamin = zasada.Split(";").ToList();

                string liczba = regulamin[1].Split("=")[0];

                string minLiczba = regulamin[1];
                string maxLiczba = regulamin[2];

                double min = 0;
                double max = 0;

                if (liczbaRegex.IsMatch(minLiczba))
                {
                    min = Zmienne[minLiczba];
                }
                else
                {
                    min = double.Parse(minLiczba);
                }

                if (liczbaRegex.IsMatch(maxLiczba))
                {
                    max = Zmienne[maxLiczba];
                }
                else
                {
                    max = double.Parse(maxLiczba);
                }

                Zmienne[liczba] = NextDouble(rng, min, max);
            }
            else if (podzielnaPrzez.IsMatch(zasada))
            {
                // [liczba2]%([liczba] or 123)%max22
                List<string> reguly = zasada.Split("%").ToList();

                string liczba = reguly[0];
                string dzielnikString = reguly[1];
                string maxString = reguly[2].Split("max")[1];

                double max = 0;
                double dzielnik = 0;

                // max value
                if (liczbaRegex.IsMatch(maxString))
                {
                    max = Zmienne[maxString];
                }
                else
                {
                    max = double.Parse(maxString);
                }


                if (liczbaRegex.IsMatch(dzielnikString))
                {
                    dzielnik = Zmienne[dzielnikString];
                }
                else
                {
                    dzielnik = double.Parse(dzielnikString);
                }

                Random rand = new Random();

                int maxMultiple = (int)(max / dzielnik);
                int randomMultiplier = rand.Next(1, maxMultiple + 1);

                double wynik = randomMultiplier * dzielnik;

                Zmienne[liczba] = wynik;
            }
            else if (rowna.IsMatch(zasada))
            {
                List<string> regulamin = zasada.Split("=").ToList();

                string liczba = regulamin[0];

                double wartosc = 0;

                if (liczbaRegex.IsMatch(regulamin[1]))
                {
                    wartosc = Zmienne[liczba];
                }
                else
                {
                    wartosc = double.Parse(regulamin[1]);
                }

                Zmienne[liczba] = wartosc;
            }
        }
    }
    private void WyodrebnijImiona()
    {
        if (Imiona.Count != 0)
        {
            return;
        }

        Regex imieRegex = new Regex(@"\[imie\d+\]");

        List<Imie> imies = DBManager.WylosujImiona(IloscImion);

        int iterator = 0;

        // Wyjęcie imion
        foreach (Match match in imieRegex.Matches(Pattern))
        {
            string key = match.Value;
            if (!Imiona.ContainsKey(key))
            {
                Imiona[key] = imies[iterator];
            }
            iterator++;
        }
    }

    static double NextDouble(Random rand, double min, double max)
    {
        return rand.NextDouble() * (max - min) + min;
    }
}