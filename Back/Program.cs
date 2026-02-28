using System;
using System.Net;

namespace Math;

public static class Program
{
    public static void Main(string[] args)
    {
        using var db = new AppDbContext();

        db.Database.EnsureCreated();

        // db.Add(new Zadanie()
        // {
        //     Temat = "Ułamki zwykłe",
        //     IloscImion = 2,
        //     Pattern = "[imie0] ma [liczba0] jabłka i podzielił je na [liczba1] ile jabłek ma [imie0]",
        //     Podpowiedz = "Podziel [liczba0] przez [liczba1]",
        //     Zasady = "[liczba0]>[liczba1]max20",
        //     IloscLiczb = 2,
        //     Wzor = "[imie0] ma {[liczba0]/[liczba1]} jabłek"
        // });

        // db.SaveChanges();

        //Zadanie zadanie = db.Zadania.Find(1)!;

        List<Zadanie> zadania = ZnajdzPoTemacie("Ułamki zwykłe");

        Zadanie zadanie = zadania[0];

        zadanie.WydobadzRozwiazanie();

        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddCors(options =>
        {
            options.AddPolicy("AllowFrontend",
                policy =>
                {
                    policy
                        .WithOrigins("http://127.0.0.1:5500")
                        .AllowAnyMethod()
                        .AllowAnyHeader();
                });
        });

        var app = builder.Build();

        app.UseCors("AllowFrontend");

        app.MapGet("/", (string message, string type) =>
        {
            return Results.Json(new
            {
                receivedMessage = message,
                receivedType = type
            });
        });

        app.MapGet("/api/getMath/", (string temat, string poziom, bool calkowite, int ilosc) =>
        {
            return Results.Json(new
            {
                t = temat,
                p = poziom,
                cal = calkowite,
                i = ilosc
            });
        });

        app.MapPost("/echo", async (HttpRequest request) =>
        {
            var body = await new StreamReader(request.Body).ReadToEndAsync();
            return Results.Json(new { received = body });
        });

        app.Run(Config.ServerURL);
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
}