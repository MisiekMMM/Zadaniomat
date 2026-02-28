using Microsoft.EntityFrameworkCore;

namespace Math;

public class AppDbContext : DbContext
{
    public DbSet<Zadanie> Zadania { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlite(Config.DBPath);
}