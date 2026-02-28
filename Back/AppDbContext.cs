using Microsoft.EntityFrameworkCore;

namespace Math;

public class AppDbContext : DbContext
{
    public DbSet<Zadanie> Zadania { get; set; }
    public DbSet<Imie> Imiona { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlite(Config.DBPath);
}