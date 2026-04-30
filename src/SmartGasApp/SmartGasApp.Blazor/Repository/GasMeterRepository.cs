using Microsoft.EntityFrameworkCore;

using SmartGasApp.Blazor.Data;
using SmartGasApp.Blazor.Repository.Interface;

namespace SmartGasApp.Blazor.Repository;

public class GasMeterRepository : Repository<GasMeter>, IGasMeterRepository
{
    public GasMeterRepository(IDbContextFactory<ApplicationDbContext> dbFactory) : base(dbFactory)
    {
    }

    public async Task<IEnumerable<GasMeter>> GetGasMetersByCustomerIdAsync(string customerId)
    {
        using var context = await DbFactory.CreateDbContextAsync();

        return await context.GasMeters
            .Include(g => g.Address)
            .Where(g => g.CustomerId == customerId)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<GasMeter?> GetGasMeterBySerialNumberAsync(string serialNumber)
    {
        using var context = await DbFactory.CreateDbContextAsync();

        return await context.GasMeters
            .Include(g => g.Address)
            .Include(g => g.Customer)
            .AsNoTracking()
            .FirstOrDefaultAsync(g => g.SerialNumber == serialNumber);
    }

    public override async Task DeleteAsync(Guid id)
    {
        using var context = await DbFactory.CreateDbContextAsync();

        var entity = await context.GasMeters
            .Include(g => g.Readings)
            .Include(g => g.Invoices)
            .FirstOrDefaultAsync(g => g.Id == id);

        if (entity != null)
        {
            if (entity.Invoices.Any())
            {
                context.Invoices.RemoveRange(entity.Invoices);
            }
            if (entity.Readings.Any())
            {
                var readingIds = entity.Readings.Select(r => r.Id).ToList();
                var notifications = await context.Notifications
                    .Where(n => n.RelatedReadingId != null && readingIds.Contains(n.RelatedReadingId.Value))
                    .ToListAsync();

                foreach (var n in notifications)
                {
                    n.RelatedReadingId = null;
                }

                context.Readings.RemoveRange(entity.Readings);
            }

            context.GasMeters.Remove(entity);
            await context.SaveChangesAsync();
        }
    }
}