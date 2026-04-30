using Microsoft.EntityFrameworkCore;

using SmartGasApp.Blazor.Data;
using SmartGasApp.Blazor.Repository.Interface;

namespace SmartGasApp.Blazor.Repository;

public class NotificationRepository : Repository<Notification>, INotificationRepository
{
    public NotificationRepository(IDbContextFactory<ApplicationDbContext> dbFactory) : base(dbFactory)
    {
    }

    public async Task<IEnumerable<Notification>> GetUnreadNotificationsByCustomerIdAsync(string customerId)
    {
        using var context = await DbFactory.CreateDbContextAsync();

        return await context.Notifications
            .Where(n => n.CustomerId == customerId && !n.IsRead)
            .OrderByDescending(n => n.CreatedAt)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<IEnumerable<Notification>> GetAllNotificationsByCustomerIdAsync(string customerId)
    {
        using var context = await DbFactory.CreateDbContextAsync();

        return await context.Notifications
            .Where(n => n.CustomerId == customerId)
            .OrderByDescending(n => n.CreatedAt)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task MarkAsReadAsync(Guid notificationId)
    {
        using var context = await DbFactory.CreateDbContextAsync();

        var notification = await context.Notifications.FindAsync(notificationId);

        if ( notification != null )
        {
            notification.IsRead = true;
            await context.SaveChangesAsync();
        }
    }
}