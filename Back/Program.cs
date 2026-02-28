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
        //     Zasady = "[liczba1]=CL;-10;100|[liczba0]>[liczba1]max300",
        //     IloscLiczb = 2,
        //     Wzor = "[imie0] ma {[liczba0]/[liczba1]} jabłek"
        // });

        // db.Add(new Imie()
        // {
        //     Value = "Michał",
        //     Plec = 'M'
        // });

        // db.Add(new Imie()
        // {
        //     Value = "Maciejka",
        //     Plec = 'K'
        // });

        // db.SaveChanges();

        List<Zadanie> zadania = DBManager.ZnajdzPoTemacie("Ułamki zwykłe");

        Zadanie zadanie = zadania[0];

        zadanie.Rozwiaz();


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
            List<Zadanie> dobraneZadania = DBManager.WybierzZadania(temat, int.Parse(poziom));

            List<ZadanieOdpowiedz> zadania = new();

            foreach (Zadanie z in dobraneZadania)
            {
                zadania.Add(z.Rozwiaz());
            }

            return Results.Json(new
            {
                z = zadania
            });
        });

        app.MapPost("/echo", async (HttpRequest request) =>
        {
            var body = await new StreamReader(request.Body).ReadToEndAsync();
            return Results.Json(new { received = body });
        });

        app.Run(Config.ServerURL);
    }


}