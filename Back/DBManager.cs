using System;
using Microsoft.EntityFrameworkCore;

namespace Math;

public static class DBManager
{
    private static readonly Random rng = new Random();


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