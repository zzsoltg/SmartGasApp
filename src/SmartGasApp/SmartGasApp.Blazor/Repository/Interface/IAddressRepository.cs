using SmartGasApp.Blazor.Data;

namespace SmartGasApp.Blazor.Repository.Interface
{
    public interface IAddressRepository : IRepository<Address>
    {
        Task<IEnumerable<Address>> GetAddressesByCustomerIdAsync(string customerId);
        Task<bool> HasGasMetersAsync(Guid addressId);
    }
}
