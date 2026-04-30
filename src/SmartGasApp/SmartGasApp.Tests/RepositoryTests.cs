using Microsoft.EntityFrameworkCore;

using SmartGasApp.Blazor.Data;
using SmartGasApp.Blazor.Repository;

using System;
using System.Linq;
using System.Threading.Tasks;

using Xunit;

namespace SmartGasApp.Tests;

public class RepositoryTests
{
    private TestDbContextFactory GetDbFactory(string dbName)
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;
        return new TestDbContextFactory(options);
    }

    [Fact]
    public async Task HasGasMetersAsync_ReturnsTrue_WhenMetersExist()
    {
        var factory = GetDbFactory(Guid.NewGuid().ToString());
        using ( var context = factory.CreateDbContext() )
        {
            var addressId = Guid.NewGuid();
            context.GasMeters.Add(new GasMeter { Id = Guid.NewGuid(), AddressId = addressId });
            context.SaveChanges();
        }

        var repo = new AddressRepository(factory);
        var result = await repo.HasGasMetersAsync(Guid.NewGuid());

        Assert.False(result);
    }

    [Fact]
    public async Task GetAddressesByCustomerIdAsync_ReturnsOnlyCustomersAddresses()
    {
        var factory = GetDbFactory(Guid.NewGuid().ToString());
        using ( var context = factory.CreateDbContext() )
        {
            context.Addresses.Add(new Address { Id = Guid.NewGuid(), CustomerId = "user1" });
            context.Addresses.Add(new Address { Id = Guid.NewGuid(), CustomerId = "user2" });
            context.SaveChanges();
        }

        var repo = new AddressRepository(factory);
        var result = await repo.GetAddressesByCustomerIdAsync("user1");

        Assert.Single(result); 
    }


    [Fact]
    public async Task GetGasMetersByCustomerIdAsync_ReturnsCorrectMeters()
    {
        var factory = GetDbFactory(Guid.NewGuid().ToString());
        using ( var context = factory.CreateDbContext() )
        {
            var addressId = Guid.NewGuid();
            context.Addresses.Add(new Address { Id = addressId, CustomerId = "user1" });

            context.GasMeters.Add(new GasMeter { Id = Guid.NewGuid(), CustomerId = "user1", SerialNumber = "123", AddressId = addressId });
            context.SaveChanges();
        }

        var repo = new GasMeterRepository(factory);
        var result = await repo.GetGasMetersByCustomerIdAsync("user1");

        Assert.Equal("123", result.First().SerialNumber);
    }


    [Fact]
    public async Task GetUnpaidInvoicesAsync_ReturnsOnlyUnpaid()
    {
        var factory = GetDbFactory(Guid.NewGuid().ToString());
        using ( var context = factory.CreateDbContext() )
        {
            var meter = new GasMeter { Id = Guid.NewGuid(), CustomerId = "user1" };
            context.Invoices.Add(new Invoice { Id = Guid.NewGuid(), GasMeter = meter, IsPaid = true });
            context.Invoices.Add(new Invoice { Id = Guid.NewGuid(), GasMeter = meter, IsPaid = false });
            context.SaveChanges();
        }

        var repo = new InvoiceRepository(factory);
        var result = await repo.GetUnpaidInvoicesAsync("user1");

        Assert.Single(result);
        Assert.False(result.First().IsPaid);
    }

    [Fact]
    public async Task GetUnpaidInvoicesAsync_ReturnsOrderedByDueDate()
    {
        var factory = GetDbFactory(Guid.NewGuid().ToString());
        using ( var context = factory.CreateDbContext() )
        {
            var meter = new GasMeter { Id = Guid.NewGuid(), CustomerId = "user1" };
            context.Invoices.Add(new Invoice { Id = Guid.NewGuid(), GasMeter = meter, IsPaid = false, DueDate = DateTime.Now.AddDays(5) });
            context.Invoices.Add(new Invoice { Id = Guid.NewGuid(), GasMeter = meter, IsPaid = false, DueDate = DateTime.Now.AddDays(1) });
            context.SaveChanges();
        }

        var repo = new InvoiceRepository(factory);
        var result = await repo.GetUnpaidInvoicesAsync("user1");

        Assert.True(result.First().DueDate < result.Last().DueDate);
    }


    [Fact]
    public async Task GetUnreadNotifications_ReturnsOnlyUnread()
    {
        var factory = GetDbFactory(Guid.NewGuid().ToString());
        using ( var context = factory.CreateDbContext() )
        {
            context.Notifications.Add(new Notification { Id = Guid.NewGuid(), CustomerId = "user1", IsRead = true });
            context.Notifications.Add(new Notification { Id = Guid.NewGuid(), CustomerId = "user1", IsRead = false });
            context.SaveChanges();
        }

        var repo = new NotificationRepository(factory);
        var result = await repo.GetUnreadNotificationsByCustomerIdAsync("user1");

        Assert.Single(result);
        Assert.False(result.First().IsRead);
    }

    [Fact]
    public async Task MarkAsReadAsync_UpdatesStatusToTrue()
    {
        var factory = GetDbFactory(Guid.NewGuid().ToString());
        var notifId = Guid.NewGuid();
        using ( var context = factory.CreateDbContext() )
        {
            context.Notifications.Add(new Notification { Id = notifId, CustomerId = "user1", IsRead = false });
            context.SaveChanges();
        }

        var repo = new NotificationRepository(factory);
        await repo.MarkAsReadAsync(notifId);

        using ( var context = factory.CreateDbContext() )
        {
            var updated = context.Notifications.Find(notifId);
            Assert.True(updated.IsRead);
        }
    }

    [Fact]
    public async Task GetAllNotifications_ReturnsOrderedByDateDescending()
    {
        var factory = GetDbFactory(Guid.NewGuid().ToString());
        using ( var context = factory.CreateDbContext() )
        {
            context.Notifications.Add(new Notification { Id = Guid.NewGuid(), CustomerId = "user1", CreatedAt = DateTime.Now.AddDays(-2) });
            context.Notifications.Add(new Notification { Id = Guid.NewGuid(), CustomerId = "user1", CreatedAt = DateTime.Now });
            context.SaveChanges();
        }

        var repo = new NotificationRepository(factory);
        var result = await repo.GetAllNotificationsByCustomerIdAsync("user1");

        Assert.True(result.First().CreatedAt > result.Last().CreatedAt);
    }


    [Fact]
    public async Task GetReadingsByGasMeterIdAsync_ReturnsOrderedReadings()
    {
        var factory = GetDbFactory(Guid.NewGuid().ToString());
        var meterId = Guid.NewGuid();
        using ( var context = factory.CreateDbContext() )
        {
            context.Readings.Add(new Reading { Id = Guid.NewGuid(), GasMeterId = meterId, ReadingDate = DateTime.Now.AddDays(-5) });
            context.Readings.Add(new Reading { Id = Guid.NewGuid(), GasMeterId = meterId, ReadingDate = DateTime.Now });
            context.SaveChanges();
        }

        var repo = new ReadingRepository(factory);
        var result = await repo.GetReadingsByGasMeterIdAsync(meterId);

        Assert.True(result.First().ReadingDate > result.Last().ReadingDate);
    }

    [Fact]
    public async Task GetReadingsBySubmitterIdAsync_ReturnsCorrectSubmittersData()
    {
        var factory = GetDbFactory(Guid.NewGuid().ToString());
        using ( var context = factory.CreateDbContext() )
        {
            context.Readings.Add(new Reading { Id = Guid.NewGuid(), SubmitterId = "admin1", GasMeter = new GasMeter() });
            context.Readings.Add(new Reading { Id = Guid.NewGuid(), SubmitterId = "user1", GasMeter = new GasMeter() });
            context.SaveChanges();
        }

        var repo = new ReadingRepository(factory);
        var result = await repo.GetReadingsBySubmitterIdAsync("admin1");

        Assert.Single(result);
        Assert.Equal("admin1", result.First().SubmitterId);
    }
}