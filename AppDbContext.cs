using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace Math;

public class AppDbContext : DbContext
{
    public DbSet<Zadanie> Zadania { get; set; }
    public DbSet<Imie> Imiona { get; set; }
    public DbSet<Uzytkownik> Uzytkownicy { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlite(Config.DBPath);
    // Source - https://stackoverflow.com/a/41257827
    // Posted by Sampath, modified by community. See post 'Timeline' for change history
    // Retrieved 2026-03-06, License - CC BY-SA 4.0

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.Entity<Uzytkownik>(entity =>
        {
            entity.HasIndex(e => e.Username).IsUnique();
        });
    }

}