using System.Security.Claims;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace Math;

public static class Program
{
    public static void Main(string[] args)
    {

        string MainPage = File.ReadAllText("wwwroot/main.html");
        string LoginPage = File.ReadAllText("wwwroot/login.html");
        string SignupPage = File.ReadAllText("wwwroot/signup.html");
        string AdminPage = File.ReadAllText("wwwroot/create.html");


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
                options.LoginPath = "/loginPage";
                options.Cookie.HttpOnly = true;
                options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
                options.ExpireTimeSpan = TimeSpan.FromDays(7);
                options.SlidingExpiration = true;
            });

        builder.Services.AddAuthorization();

        WebApplication app = builder.Build();

        app.UseAuthentication();
        app.UseAuthorization();

        // ------------------- Endpointy -------------------

        // Testowy endpoint (nie chroniony)

        //app.MapGet("/", () => Results.Json(new { message = "Welcome!" }));

        // ------ Assets --------

        // app.MapGet("maths.png", () => Results.File(File.ReadAllBytes("wwwroot/maths.png")));

        // app.MapGet("icon.ico", () => Results.File(File.ReadAllBytes("wwwroot/icon.ico")));

        // app.MapGet("styleMain.css", () => Results.File(File.ReadAllBytes("wwwroot/styleMain.css"), "text/css"));

        // app.MapGet("styleLogin.css", () => Results.File(File.ReadAllBytes("wwwroot/styleLogin.css"), "text/css"));

        app.MapGet("/asset", (string n, ILoggerFactory factory) =>
        {
            ILogger logger = factory.CreateLogger("Asset");

            Dictionary<string, (string Path, string Mime)> NamePathType = new();

            NamePathType.Add("maths.png", ("wwwroot/maths.png", "image/png"));
            NamePathType.Add("icon.ico", ("wwwroot/icon.ico", "image/x-icon"));
            NamePathType.Add("styleMain.css", ("wwwroot/styleMain.css", "text/css"));
            NamePathType.Add("styleLogin.css", ("wwwroot/styleLogin.css", "text/css"));
            NamePathType.Add("login.js", ("wwwroot/login/login.js", "application/javascript"));
            NamePathType.Add("styleSignup.css", ("wwwroot/styleSignup.css", "text/css"));
            NamePathType.Add("scriptMain.js", ("wwwroot/scriptMain.js", "application/javascript"));
            NamePathType.Add("styleAdmin.css", ("wwwroot/styleAdmin.css", "text/css"));

            if (NamePathType.Keys.Contains(n))
            {
                logger.LogInformation("Wysyłanie assetu: " + n);
                return Results.File(File.ReadAllBytes(NamePathType[n].Path), NamePathType[n].Mime);
            }
            else
            {
                return Results.NotFound();
            }
        });

        // ---- Inne endpointy


        app.MapGet("/", async (ClaimsPrincipal? user, ILoggerFactory factory) =>
        {
            ILogger logger = factory.CreateLogger("MainPage");

            logger.LogInformation("Połączenie - strona główna");

            if (user?.Identity?.IsAuthenticated != true)
            {
                return Results.Redirect("/loginPage?u=0");
            }

            ZnalezionyUzytkownik uzytkownik = await DBManager.WydobadzHasloZNazwyUzytkownika(user.Identity.Name!);

            if (uzytkownik.Uzytkownik.IsAdmin)
            {
                return Results.Content(MainPage.Replace("<p style=\"display: none;\">Nic tu nie ma</p>", "<button onclick=\"window.location.href='/admin'\" id=\"dodajBtn\">Dodaj</button>"), "text/html");
            }

            return Results.Content(MainPage, "text/html");
        });

        app.MapGet("loginPage", (ILoggerFactory factory, int? u) =>
        {
            ILogger logger = factory.CreateLogger("LoginPage");
            logger.LogInformation("Połączenie - strona logowania");

            if (u == 1)
            {
                return Results.Content(LoginPage, "text/html");
            }
            else if (u == 0)
            {
                return Results.Content(LoginPage.Replace("<p id=\"invalid\">Niepoprawny login lub hasło!</p>", ""), "text/html");
            }
            else if (u == 2)
            {
                return Results.Content(LoginPage.Replace("<p id=\"invalid\">Niepoprawny login lub hasło!</p>", "<p id=\"invalid\" style=\"color: lightgreen; \">Utworzono użytkownika! Możesz się teraz zalogować.</p>"), "text/html");
            }
            else
            {
                return Results.Content(LoginPage, "text/html");
            }

        });

        app.MapGet("signupPage", (ILoggerFactory factory) =>
        {
            ILogger logger = factory.CreateLogger("SignupPage");

            logger.LogInformation("Połączenie - strona rejestracji");

            return Results.Content(SignupPage, "text/html");
        });

        app.MapGet("admin", async (ILoggerFactory factory, ClaimsPrincipal? user, int? l) =>
        {
            ILogger logger = factory.CreateLogger("AdminPage");

            logger.LogInformation("Połączenie - Panel administracyjny");

            ZnalezionyUzytkownik uzytkownik = await DBManager.WydobadzHasloZNazwyUzytkownika(user!.Identity!.Name!);

            if (uzytkownik.Uzytkownik.IsAdmin)
            {
                if (l == 0)
                {
                    return Results.Content(AdminPage, "text/html");
                }
                else if (l == 1)
                {
                    return Results.Content(AdminPage.Replace("<p id=\"createStatusZadania\"></p>", "<p id=\"createStatusZadania\">Załadowano zadania</p>"), "text/html");
                }
                else if (l == 2)
                {
                    return Results.Content(AdminPage.Replace("<p id=\"createStatusImages\"></p>", "<p id=\"createStatusImages\">Załadowano zdjęcia</p>"), "text/html");
                }
                else
                {
                    return Results.Content(AdminPage, "text/html");
                }
            }
            else
            {
                return Results.Redirect("/");
            }
        }).RequireAuthorization();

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
        app.MapPost("/login", async ([FromForm] UserLogin login, HttpContext context, ILoggerFactory factory) =>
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
                //return Results.Ok(new { hasAdmin = found.Uzytkownik.IsAdmin, htmlContent = "" });
                return Results.Redirect("/");
            }

            logger.LogInformation($"Błędne hasło dla loginu {login}");
            return Results.Redirect("/loginPage?u=1");
        }).DisableAntiforgery();

        // Logout
        app.MapPost("/logout", async (HttpContext context) =>
        {
            await context.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return Results.Ok(new { message = "Logged out!" });
        });

        app.MapPost("/signup", async ([FromForm] SignupRequest signup, ILoggerFactory factory) =>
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

            return Results.Redirect("loginPage?u=2");
        }).DisableAntiforgery();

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

            return Results.Redirect("/admin?l=1");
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

            return Results.Redirect("/admin?l=2");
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