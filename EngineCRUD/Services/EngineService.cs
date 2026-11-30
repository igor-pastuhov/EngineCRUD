using EngineCRUD.Models;
using EngineCRUD.Data;
using Microsoft.EntityFrameworkCore;

namespace EngineCRUD.Services;

public class EngineService
{
    // Храним путь к БД, но не один статический контекст
    private readonly string _dbPath;

    public EngineService()
    {
        _dbPath = Path.Combine(FileSystem.AppDataDirectory, "engines.db");
    }

    private AppDbContext CreateContext() => new AppDbContext(_dbPath);

    public async Task<List<Engine>> GetEnginesAsync()
    {
        using var context = CreateContext();
        return await context.Engines.ToListAsync();
    }

    public async Task AddEngineAsync(Engine engine)
    {
        using var context = CreateContext();
        context.Engines.Add(engine);
        await context.SaveChangesAsync();
    }

    public async Task UpdateEngineAsync(Engine engine)
    {
        using var context = CreateContext();
        context.Engines.Update(engine);
        await context.SaveChangesAsync();
    }

    public async Task DeleteEngineAsync(Engine engine)
    {
        using var context = CreateContext();
        context.Engines.Remove(engine);
        await context.SaveChangesAsync();
    }
}