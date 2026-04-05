using System.Security.Claims;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Math;

public static class Program
{
    public static void Main(string[] args)
    {

        using (var db = new AppDbContext())
        {
            db.Database.EnsureCreated();
        }
        ;

        // using (var db = new AppDbContext())
        // {
        //     db.Add(new Zadanie()
        //     {
        //         Temat = "Ułamki zwykłe",
        //         IloscImion = 2,
        //         Pattern = "[imie0] ma [liczba0] jabłka i podzielił je na [liczba1] ile jabłek ma [imie0]",
        //         Podpowiedz = "Podziel [liczba0] przez [liczba1]",
        //         Zasady = "[liczba1]=CL;-10;100|[liczba0]>[liczba1]max300",
        //         IloscLiczb = 2,
        //         Wzor = "[imie0] ma {[liczba0]/[liczba1]} jabłek",
        //         PoziomTrudnosci = 1
        //     });

        //     db.Add(new Imie()
        //     {
        //         Value = "Michał",
        //         Plec = 'M'
        //     });

        //     db.Add(new Imie()
        //     {
        //         Value = "Maciejka",
        //         Plec = 'K'
        //     });

        //     db.Add(new Uzytkownik()
        //     {
        //         Username = "user1",
        //         Password = "03ac674216f3e15c761ee1a5e255f067953623c8b388b4459e13f978d7c846f4"
        //     });

        //     db.Add(new Uzytkownik()
        //     {
        //         Username = "admin",
        //         Password = "03ac674216f3e15c761ee1a5e255f067953623c8b388b4459e13f978d7c846f4",
        //         IsAdmin = true
        //     });

        //     db.SaveChanges();
        // }

        using (var db = new AppDbContext())
        {
            if (db.Uzytkownicy.Where(z => z.Username == "admin").ToList().Count == 0)
            {
                db.Add(new Uzytkownik()
                {
                    Username = "admin",
                    Password = "03ac674216f3e15c761ee1a5e255f067953623c8b388b4459e13f978d7c846f4",
                    IsAdmin = true
                });

                db.SaveChanges();
            }
        }

        Zadanie testoweZadanie = new Zadanie()
        {
            Temat = "Ułamki zwykłe",
            IloscImion = 0,
            Pattern = "a) Ulamek([liczba1],[liczba2]) + Ulamek([liczba3],[liczba4])",
            Podpowiedz = "Podziel [liczba1] przez [liczba2]",
            Zasady = "[liczba1]=CL;1;5|[liczba2]>[liczba1]max10|[liczba3]=CL;1;5|[liczba4]>[liczba3]max10",
            Calkowite = true,
            Wzor = "{Ulamek([liczba1],[liczba2]) + Ulamek([liczba3],[liczba4])}",
            PoziomTrudnosci = 1
        };

        // Zadanie calkowiteTrue = new Zadanie()
        // {
        //     Temat = "test",
        //     IloscImion = 0,
        //     Pattern = "a",
        //     Podpowiedz = "Calkowite true",
        //     Zasady = "abcdefg",
        //     Calkowite = true,
        //     Wzor = "Calkowite true",
        //     PoziomTrudnosci = 1
        // };

        // Zadanie calkowiteFalse = new Zadanie()
        // {
        //     Temat = "test",
        //     IloscImion = 0,
        //     Pattern = "b",
        //     Podpowiedz = "Calkowite False",
        //     Zasady = "abcdefg",
        //     Calkowite = false,
        //     Wzor = "Calkowite False",
        //     PoziomTrudnosci = 1
        // };

        // using (var db = new AppDbContext())
        // {
        //     db.Add(calkowiteFalse);
        //     db.Add(calkowiteTrue);

        //     db.SaveChanges();
        // }

        var rozwiazanie = testoweZadanie.Rozwiaz();

        WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

        // Cookie authentication
        builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
            .AddCookie(options =>
            {
                options.LoginPath = "/login";
                options.Cookie.HttpOnly = true;
                options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
                options.ExpireTimeSpan = TimeSpan.FromDays(7);
                options.SlidingExpiration = true;
            });

        builder.Services.AddAuthorization();

        WebApplication app = builder.Build();

        // Serve frontend from wwwroot
        app.UseDefaultFiles();  // serves index.html automatically
        app.UseStaticFiles();   // serves JS, CSS, images

        app.UseAuthentication();
        app.UseAuthorization();

        // ------------------- Endpoints -------------------

        // Test endpoint (not protected)
        //app.MapGet("/", () => Results.Json(new { message = "Welcome!" }));

        // Protected math endpoint
        app.MapGet("/getMath", (string temat, string poziom, bool calkowite, int ilosc, ILoggerFactory factory) =>
        {
            ILogger logger = factory.CreateLogger("GetMath");

            logger.LogInformation($"t {temat}, p {poziom}, c {calkowite}, i {ilosc}");

            int level = 0;

            if (poziom == "losowy")
            {
                level = -1;
            }
            else
            {
                level = int.Parse(poziom);
            }

            List<Zadanie> dobraneZadania = DBManager.WybierzZadania(temat, level, ilosc, calkowite);
            List<ZadanieOdpowiedz> zadania = new();

            string log = "";

            foreach (Zadanie z in dobraneZadania)
            {
                var odpowiedz = z.Rozwiaz();

                odpowiedz.ZamienNaHtml();

                zadania.Add(odpowiedz);
                log += $"{z.Id}\n";
            }

            logger.LogInformation($"Zwracanie poniższych zadań: {log}");

            return Results.Json(new { z = zadania });
        }).RequireAuthorization();

        // Echo endpoint (not protected)
        app.MapPost("/echo", async (HttpRequest request) =>
        {
            var body = await new StreamReader(request.Body).ReadToEndAsync();
            return Results.Json(new { received = body });
        });

        // Login
        app.MapPost("/login", async (UserLogin login, HttpContext context, ILoggerFactory factory) =>
        {
            ILogger logger = factory.CreateLogger("Login");

            // using (SHA256 sHA = SHA256.Create())
            // {
            //     string hash = Hasher.HashSha256("1234", sHA);
            // }

            string hashedPassword = "";

            using (SHA256 sHA = SHA256.Create())
            {
                hashedPassword = Hasher.HashSha256(login.Password, sHA);
            }

            ZnalezionyUzytkownik found = await DBManager.WydobadzHasloZNazwyUzytkownika(login.Username);

            string userHash = found.Znaleziono == true ? found.Uzytkownik.Password : "";

            if (found.Znaleziono && userHash == hashedPassword)
            {
                var claims = new List<Claim> { new Claim(ClaimTypes.Name, login.Username) };
                var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                var principal = new ClaimsPrincipal(identity);

                // Persistent cookie
                var authProperties = new AuthenticationProperties
                {
                    IsPersistent = true,
                    ExpiresUtc = DateTimeOffset.UtcNow.AddDays(7),
                    AllowRefresh = true
                };

                await context.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal, authProperties);
                logger.LogInformation($"Zalogowano użytkownika {identity.Name}");
                return Results.Ok(new { hasAdmin = found.Uzytkownik.IsAdmin, htmlContent = "" });
            }

            logger.LogInformation($"Błędne hasło dla loginu {login}");
            return Results.Unauthorized();
        });

        // Logout
        app.MapPost("/logout", async (HttpContext context) =>
        {
            await context.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return Results.Ok(new { message = "Logged out!" });
        });

        app.MapPost("/signup", async (SignupRequest signup, ILoggerFactory factory) =>
        {
            ILogger logger = factory.CreateLogger("SignUp");

            string username = signup.Username;
            string password = signup.Password;

            using (var db = new AppDbContext())
            {
                // Check if user already exists
                var existingUser = await db.Uzytkownicy
                    .FirstOrDefaultAsync(u => u.Username == username);

                if (existingUser != null)
                {
                    logger.LogInformation($"Signup failed. User {username} already exists.");
                    return Results.Conflict("User already exists");
                }

                string hash = "";

                using (SHA256 sha = SHA256.Create())
                {
                    hash = Hasher.HashSha256(password, sha);
                }

                db.Add(new Uzytkownik()
                {
                    Username = username,
                    Password = hash
                });

                logger.LogInformation($"Created user {username}");

                await db.SaveChangesAsync();
            }

            return Results.Ok();
        });

        // Secure test endpoint
        // Secure test endpoint
        app.MapGet("/secure", async (ClaimsPrincipal user) =>
        {
            ZnalezionyUzytkownik found = await DBManager.WydobadzHasloZNazwyUzytkownika(user.Identity!.Name!);


            return Results.Ok(new { hasAdmin = found.Uzytkownik.IsAdmin, htmlContent = "" });
        }).RequireAuthorization();

        // Problem Image endpoint

        app.MapGet("/image", (string name, ILoggerFactory factory, ClaimsPrincipal user) =>
        {
            var logger = factory.CreateLogger("ImageEndpoint");

            logger.LogInformation("Image requested: " + name);

            string path = Path.Combine(Environment.CurrentDirectory, "Images", name);

            if (File.Exists(path) && new DirectoryInfo(path).Parent!.Name == "Images")
            {
                logger.LogInformation($"Wysyłanie zdjęcia {path}");
                return Results.File(File.ReadAllBytes(path));
            }
            else if (!File.Exists(path))
            {
                logger.LogWarning($"Zdjęcie {path} nie istnieje!");
                return Results.NotFound();
            }
            else
            {
                logger.LogError($"Użytkownik {user.Identity!.Name} próbował ataku path injection!");
                //return Results.File(File.ReadAllBytes(path)); // Path injection real (:
                return Results.BadRequest("🖕🖕🖕🖕"); // 
            }
        }).RequireAuthorization();

        app.MapPost("/create", async (
            string temat,
            string poziom,
            int iloscImion,
            string pattern,
            string podpowiedz,
            string zasady,
            string wzor,
            ClaimsPrincipal user,
            ILoggerFactory factory) =>
        {
            ILogger logger = factory.CreateLogger("Create");

            ZnalezionyUzytkownik found = await DBManager.WydobadzHasloZNazwyUzytkownika(user.Identity!.Name!);

            if (!found.Uzytkownik.IsAdmin)
                return Results.BadRequest("No permission!");

            using (var db = new AppDbContext())
            {
                var zadanie = new Zadanie()
                {
                    Temat = temat,
                    PoziomTrudnosci = int.Parse(poziom),
                    IloscImion = iloscImion,
                    Pattern = pattern,
                    Podpowiedz = podpowiedz,
                    Zasady = zasady,
                    Wzor = wzor
                };

                db.Add(zadanie);
                db.SaveChanges();
            }

            logger.LogInformation("Created a zadanie");
            return Results.Ok();
        }).RequireAuthorization();

        app.MapGet("/setZadania", async (ClaimsPrincipal user, ILoggerFactory factory) =>
        {
            var logger = factory.CreateLogger("SetTopics");

            logger.LogInformation($"Użytkownik {user.Identity!.Name} próbuje wczytać zadania z plików.");

            ZnalezionyUzytkownik found = await DBManager.WydobadzHasloZNazwyUzytkownika(user.Identity!.Name!);

            if (!found.Uzytkownik.IsAdmin)
            {
                logger.LogWarning($"Użytkownik {user.Identity!.Name!} nie ma odpowiednich uprawnień!");

                return Results.BadRequest("Nie posiadasz uprawnień!");
            }

            //Zadania z plików

            foreach (string file in Directory.GetFiles("ToAdd/"))
            {
                using (var db = new AppDbContext())
                {
                    string[] lines = File.ReadAllText(file).Split("(end)");

                    Zadanie zadanie = new()
                    {
                        Temat = lines[0].ReplaceLineEndings().Trim(),
                        PoziomTrudnosci = int.Parse(lines[1].ReplaceLineEndings().Trim()),
                        IloscImion = int.Parse(lines[2].ReplaceLineEndings().Trim()),
                        Pattern = lines[3].ReplaceLineEndings().Trim(),
                        Podpowiedz = lines[4].ReplaceLineEndings().Trim(),
                        Zasady = lines[5].ReplaceLineEndings().Trim(),
                        Calkowite = bool.Parse(lines[6].ReplaceLineEndings().Trim()),
                        Wzor = lines[7],
                    };

                    if (lines.Length == 9)
                    {
                        zadanie.SciezkaZdjecia = lines[8].ReplaceLineEndings().Trim();
                    }

                    db.Add(zadanie);

                    db.SaveChanges();
                }
            }

            return Results.Ok("Wczytano z plików");
        }).RequireAuthorization();

        app.MapGet("/getTopics", async () =>
        {
            using (var db = new AppDbContext())
            {
                var topics = await db.Zadania
            .Select(z => z.Temat)
            .Distinct()
            .ToListAsync();

                return Results.Json(new
                {
                    t = topics
                });
            }
        }).RequireAuthorization();

        app.MapPost("/upload", async (IFormFileCollection files, ILoggerFactory factory, ClaimsPrincipal user) =>
        {
            ILogger logger = factory.CreateLogger("Upload");

            logger.LogInformation($"Użytkownik {user.Identity!.Name} próbuje wgrać pliki zadań.");

            ZnalezionyUzytkownik found = await DBManager.WydobadzHasloZNazwyUzytkownika(user.Identity!.Name!);

            if (!found.Uzytkownik.IsAdmin)
            {
                logger.LogWarning($"Użytkownik {user.Identity!.Name!} nie ma odpowiednich uprawnień!");

                return Results.BadRequest("Nie posiadasz uprawnień!");
            }

            int ilosc = 0;

            foreach (var fileBytes in files)
            {
                ilosc += 1;
                using (var db = new AppDbContext())
                {
                    using var reader = new StreamReader(fileBytes.OpenReadStream());
                    string file = await reader.ReadToEndAsync();

                    string[] lines = file.Split("(end)");

                    Zadanie zadanie = new()
                    {
                        Temat = lines[0].ReplaceLineEndings().Trim(),
                        PoziomTrudnosci = int.Parse(lines[1].ReplaceLineEndings().Trim()),
                        IloscImion = int.Parse(lines[2].ReplaceLineEndings().Trim()),
                        Pattern = lines[3].ReplaceLineEndings().Trim(),
                        Podpowiedz = lines[4].ReplaceLineEndings().Trim(),
                        Zasady = lines[5].ReplaceLineEndings().Trim(),
                        Calkowite = bool.Parse(lines[6].ReplaceLineEndings().Trim()),
                        Wzor = lines[7],
                    };

                    if (lines.Length == 9)
                    {
                        zadanie.SciezkaZdjecia = lines[8].ReplaceLineEndings().Trim();
                    }

                    db.Add(zadanie);

                    db.SaveChanges();
                }
            }

            logger.LogInformation($"Wgrano {ilosc} zadań");

            return Results.Ok($"Wgrano {ilosc} zadań");
        }).RequireAuthorization().DisableAntiforgery();

        app.MapPost("/imageUpload", async (IFormFileCollection files, ILoggerFactory factory, ClaimsPrincipal user) =>
        {
            ILogger logger = factory.CreateLogger("ImageUpload");

            logger.LogInformation($"Użytkownik {user.Identity!.Name} próbuje wgrać pliki zadań.");

            ZnalezionyUzytkownik found = await DBManager.WydobadzHasloZNazwyUzytkownika(user.Identity!.Name!);

            if (!found.Uzytkownik.IsAdmin)
            {
                logger.LogWarning($"Użytkownik {user.Identity!.Name!} nie ma odpowiednich uprawnień!");

                return Results.BadRequest("Nie posiadasz uprawnień!");
            }

            int ilosc = 0;

            foreach (var file in files)
            {
                ilosc += 1;

                string path = Path.Combine("Images", file.Name);

                Directory.CreateDirectory("Images");

                using var stream = File.Create(path);
                await file.CopyToAsync(stream);
            }

            logger.LogInformation($"Wgrano {ilosc} zdjęć");

            return Results.Ok($"Wgrano {ilosc} zdjęć");
        }).RequireAuthorization().DisableAntiforgery();

        // ---------------------------------------------------

        if (File.Exists("sussyBaka"))
        {
            app.Run(Config.ServerURL); // e.g., http://localhost:5005
        }
        else
        {
            app.Run();
        }
    }

    record UserLogin(string Username, string Password);
    record SignupRequest(string Username, string Password);
}