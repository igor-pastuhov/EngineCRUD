using Microsoft.EntityFrameworkCore;
using EngineCRUD.Models;

namespace EngineCRUD.Data;

public class AppDbContext : DbContext
{
    public DbSet<Engine> Engines { get; set; }
    private readonly string _dbPath;

    public AppDbContext(string dbPath)
    {
        _dbPath = dbPath;
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite($"Filename={_dbPath}");
    }
}