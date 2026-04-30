using SmartGasApp.Blazor.Data;

namespace SmartGasApp.Blazor.Repository.Interface
{
    public interface IInvoiceRepository : IRepository<Invoice>
    {
        Task<IEnumerable<Invoice>> GetInvoicesByCustomerIdAsync(string customerId);
        Task<IEnumerable<Invoice>> GetUnpaidInvoicesAsync(string customerId);
    }
}