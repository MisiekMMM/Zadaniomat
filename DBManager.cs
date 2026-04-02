using System;
using Microsoft.EntityFrameworkCore;

namespace Math;

public static class DBManager
{
    private static readonly Random rng = new Random();

    public async static Task<ZnalezionyUzytkownik> WydobadzHasloZNazwyUzytkownika(string nazwaUzytkownika)
    {
        using (var db = new AppDbContext())
        {
            var uzytkownik = await db.Uzytkownicy.Where(user => user.Username == nazwaUzytkownika)
            .Select(user => new Uzytkownik() { Id = user.Id, Username = user.Username, Password = user.Password, IsAdmin = user.IsAdmin })
            .FirstOrDefaultAsync();

            bool czyZnaleziono = uzytkownik != null;

            return new ZnalezionyUzytkownik(czyZnaleziono, uzytkownik!);
        }
    }

    public static List<Zadanie> WybierzZadania(string temat, int level, int ilosc, bool calkowite)
    {
        using var db = new AppDbContext();

        List<Zadanie> filtered = new();

        // Filter Zadania by temat and level
        if (level == -1)
        {
            filtered = db.Zadania
                                     .Where(z => z.Temat == temat && z.Calkowite == calkowite)
                                     .ToList();
        }
        else
        {
            filtered = db.Zadania
                         .Where(z => z.Temat == temat && z.PoziomTrudnosci == level && z.Calkowite == calkowite)
                         .ToList();
        }

        if (filtered.Count == 0 || ilosc <= 0)
            return new List<Zadanie>();

        if (ilosc >= filtered.Count)
            return filtered.OrderBy(z => z.Id).ToList();

        var selected = new List<Zadanie>();
        var usedIndices = new HashSet<int>();

        while (selected.Count < ilosc)
        {
            int randomIndex = rng.Next(filtered.Count);
            if (!usedIndices.Contains(randomIndex))
            {
                usedIndices.Add(randomIndex);
                selected.Add(filtered[randomIndex]);
            }
        }

        return selected;
    }

    public static List<Zadanie> ZnajdzPoTemacie(string temat)
    {
        using var db = new AppDbContext();

        // Query the database for all Zadanie with matching temat

        var wynik = db.Zadania
                      .Where(z => z.Temat == temat)
                      .ToList();

        return wynik;
    }


    public static List<Imie> WylosujImiona(int ilosc)
    {
        using var db = new AppDbContext();

        int total = db.Imiona.Count();
        if (total == 0 || ilosc <= 0)
            return new List<Imie>();

        if (ilosc >= total)
        {
            return db.Imiona.OrderBy(i => i.Id).ToList();
        }

        var allIds = db.Imiona.Select(i => i.Id).ToList();
        var selectedIds = new HashSet<int>();

        while (selectedIds.Count < ilosc)
        {
            int randomIndex = rng.Next(allIds.Count);
            selectedIds.Add(allIds[randomIndex]);
        }

        var wynik = db.Imiona
                      .Where(i => selectedIds.Contains(i.Id))
                      .ToList();

        return wynik;
    }
}