using Microsoft.EntityFrameworkCore;

using SmartGasApp.Blazor.Data;
using SmartGasApp.Blazor.Repository.Interface;

namespace SmartGasApp.Blazor.Repository;

public class InvoiceRepository : Repository<Invoice>, IInvoiceRepository
{
    public InvoiceRepository(IDbContextFactory<ApplicationDbContext> dbFactory) : base(dbFactory)
    {
    }

    public async Task<IEnumerable<Invoice>> GetInvoicesByCustomerIdAsync(string customerId)
    {
        using var context = await DbFactory.CreateDbContextAsync();

        return await context.Invoices
            .Include(i => i.GasMeter)
            .Where(i => i.GasMeter.CustomerId == customerId)
            .OrderByDescending(i => i.DueDate)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<IEnumerable<Invoice>> GetUnpaidInvoicesAsync(string customerId)
    {
        using var context = await DbFactory.CreateDbContextAsync();

        return await context.Invoices
            .Include(i => i.GasMeter)
            .Where(i => i.GasMeter.CustomerId == customerId && !i.IsPaid)
            .OrderBy(i => i.DueDate)
            .AsNoTracking()
            .ToListAsync();
    }
}