using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data;
using System.Net;
using System.Net.Http.Headers;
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
    public int IloscImion { get; set; }
    public string Pattern { get; set; } = String.Empty;
    public string Podpowiedz { get; set; } = String.Empty;
    public string Zasady { get; set; } = String.Empty;
    public int IloscLiczb { get; set; }
    public string Wzor { get; set; } = string.Empty;

    [NotMapped]
    private string Rozwiazanie { get; set; } = string.Empty;
    [NotMapped]
    private Dictionary<string, double> Zmienne = new();
    [NotMapped]
    private Dictionary<string, string> Imiona = new();
    [NotMapped]
    private List<string> ZasadyLista = new();



    public string WydobadzRozwiazanie()
    {
        if (Rozwiazanie != String.Empty)
        {
            return Rozwiazanie;
        }
        else
        {
            Regex imieRegex = new Regex(@"\[imie\d+\]");
            Regex liczbaRegex = new Regex(@"\[liczba\d+\]");


            //Wyjęcie zasad

            ZasadyLista = Zasady.Split("|").ToList();

            // Wyjęcie imion
            foreach (Match match in imieRegex.Matches(Pattern))
            {
                string key = match.Value;
                if (!Imiona.ContainsKey(key))
                {
                    Imiona[key] = "";
                }
            }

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
                Regex mniejsza = new(@"\[liczba\d+\]<\[liczba\d+\]min\d+");
                Regex wieksza = new(@"\[liczba\d+\]>\[liczba\d+\]max\d+");

                Regex calkowitaLosowa = new(@"^\[.*?\]=CL;(-?\d+|\[.*?\]);(-?\d+|\[.*?\])$");
                Regex losowa = new(@"^\[.*?\]=?L;(-?\d+(?:\.\d+)?|\[.*?\]);(-?\d+(?:\.\d+)?|\[.*?\])$");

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
            }


            //Rozwiązanie

            Rozwiazanie = Wzor;

            Regex dzialanieRegex = new(@"\{.*?\}");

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

                var exp = new Expression(dzialanie);
                var result = exp.Evaluate();

                Rozwiazanie = Rozwiazanie.Replace(matchDzialanie.Value, result.ToString());
            }

            return Rozwiazanie;
        }
    }

    static double NextDouble(Random rand, double min, double max)
    {
        return rand.NextDouble() * (max - min) + min;
    }
}