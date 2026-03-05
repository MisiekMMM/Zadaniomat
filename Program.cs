using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace Math;

public static class Program
{
    public static void Main(string[] args)
    {
        // Test users
        var users = new Dictionary<string, string>
        {
            { "user1", "1234" },
            { "user2", "password2" }
        };

        using var db = new AppDbContext();
        db.Database.EnsureCreated();

        // Example: preload some data if needed
        // db.SaveChanges();

        var builder = WebApplication.CreateBuilder(args);

        // Cookie authentication
        builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
            .AddCookie(options =>
            {
                options.LoginPath = "/login";          // redirect here if not authenticated
                options.Cookie.HttpOnly = true;
                options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
                options.ExpireTimeSpan = TimeSpan.FromDays(7); // persistent cookie
                options.SlidingExpiration = true;
            });

        builder.Services.AddAuthorization();

        var app = builder.Build();

        // Serve frontend from wwwroot
        app.UseDefaultFiles();  // serves index.html automatically
        app.UseStaticFiles();   // serves JS, CSS, images

        app.UseAuthentication();
        app.UseAuthorization();

        // ------------------- Endpoints -------------------

        // Test endpoint (not protected)
        //app.MapGet("/", () => Results.Json(new { message = "Welcome!" }));

        // Protected math endpoint
        app.MapGet("/api/getMath", (string temat, string poziom, bool calkowite, int ilosc) =>
        {
            List<Zadanie> dobraneZadania = DBManager.WybierzZadania(temat, int.Parse(poziom));
            List<ZadanieOdpowiedz> zadania = new();

            foreach (Zadanie z in dobraneZadania)
            {
                zadania.Add(z.Rozwiaz());
            }

            return Results.Json(new { z = zadania });
        }).RequireAuthorization();

        // Echo endpoint (not protected)
        app.MapPost("/echo", async (HttpRequest request) =>
        {
            var body = await new StreamReader(request.Body).ReadToEndAsync();
            return Results.Json(new { received = body });
        });

        // Login
        app.MapPost("/login", async (UserLogin login, HttpContext context) =>
        {
            if (users.TryGetValue(login.Username, out var pwd) && pwd == login.Password)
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
                return Results.Ok(new { message = "Logged in!" });
            }

            return Results.Unauthorized();
        });

        // Logout
        app.MapPost("/logout", async (HttpContext context) =>
        {
            await context.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return Results.Ok(new { message = "Logged out!" });
        });

        // Secure test endpoint
        app.MapGet("/secure", (ClaimsPrincipal user) =>
        {
            return Results.Ok(new { message = $"Hello, {user.Identity?.Name}!" });
        }).RequireAuthorization();

        // ---------------------------------------------------

        //app.Run(Config.ServerURL); // e.g., http://localhost:5005
        var port = Environment.GetEnvironmentVariable("PORT") ?? "5000";
        app.Run($"http://0.0.0.0:{port}");
    }

    record UserLogin(string Username, string Password);
}