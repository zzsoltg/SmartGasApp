using Microsoft.EntityFrameworkCore;

using SmartGasApp.Blazor.Data;
using SmartGasApp.Blazor.Repository.Interface;

namespace SmartGasApp.Blazor.Repository;

public class Repository<T> : IRepository<T> where T : class
{
    protected readonly IDbContextFactory<ApplicationDbContext> DbFactory;

    public Repository(IDbContextFactory<ApplicationDbContext> dbFactory)
    {
        DbFactory = dbFactory;
    }

    public async Task<IEnumerable<T>> GetAllAsync()
    {
        using var context = await DbFactory.CreateDbContextAsync();
        return await context.Set<T>().AsNoTracking().ToListAsync();
    }

    public async Task<T?> GetByIdAsync(Guid id)
    {
        using var context = await DbFactory.CreateDbContextAsync();

        return await context.Set<T>().FindAsync(id);
    }

    public async Task AddAsync(T entity)
    {
        using var context = await DbFactory.CreateDbContextAsync();

        await context.Set<T>().AddAsync(entity);
        await context.SaveChangesAsync();
    }

    public async Task UpdateAsync(T entity)
    {
        using var context = await DbFactory.CreateDbContextAsync();

        context.Set<T>().Update(entity);
        await context.SaveChangesAsync();
    }

    public virtual async Task DeleteAsync(Guid id)
    {
        using var context = await DbFactory.CreateDbContextAsync();

        var entity = await context.Set<T>().FindAsync(id);
        if ( entity != null )
        {
            context.Set<T>().Remove(entity);
            await context.SaveChangesAsync();
        }
    }
}