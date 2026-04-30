using Microsoft.EntityFrameworkCore;
using SmartGasApp.Blazor.Data;
using SmartGasApp.Blazor.Repository.Interface;

namespace SmartGasApp.Blazor.Repository;

public class AddressRepository : Repository<Address>, IAddressRepository
{
    public AddressRepository(IDbContextFactory<ApplicationDbContext> dbFactory) : base(dbFactory)
    {
    }

    public async Task<IEnumerable<Address>> GetAddressesByCustomerIdAsync(string customerId)
    {
        using var context = await DbFactory.CreateDbContextAsync();

        return await context.Addresses
            .Where(a => a.CustomerId == customerId)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<bool> HasGasMetersAsync(Guid addressId)
    {
        using var context = await DbFactory.CreateDbContextAsync();
        return await context.GasMeters.AnyAsync(g => g.AddressId == addressId);
    }
}

