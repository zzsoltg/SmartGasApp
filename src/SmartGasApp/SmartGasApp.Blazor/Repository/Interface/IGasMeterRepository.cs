using SmartGasApp.Blazor.Data;

namespace SmartGasApp.Blazor.Repository.Interface
{
    public interface IGasMeterRepository : IRepository<GasMeter>
    {
        Task<IEnumerable<GasMeter>> GetGasMetersByCustomerIdAsync(string customerId);
        Task<GasMeter?> GetGasMeterBySerialNumberAsync(string serialNumber);
    }
}
