using SmartGasApp.Blazor.Data;

namespace SmartGasApp.Blazor.Repository.Interface
{
    public interface INotificationRepository : IRepository<Notification>
    {
        Task<IEnumerable<Notification>> GetUnreadNotificationsByCustomerIdAsync(string customerId);
        Task<IEnumerable<Notification>> GetAllNotificationsByCustomerIdAsync(string customerId);
        Task MarkAsReadAsync(Guid notificationId);
    }
}