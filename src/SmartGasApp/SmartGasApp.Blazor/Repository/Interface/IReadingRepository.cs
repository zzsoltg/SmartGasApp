using SmartGasApp.Blazor.Data;

namespace SmartGasApp.Blazor.Repository.Interface
{
    public interface IReadingRepository : IRepository<Reading>
    {
        Task<IEnumerable<Reading>> GetReadingsByGasMeterIdAsync(Guid gasMeterId);
        Task<IEnumerable<Reading>> GetPendingReadingsAsync();
        Task<IEnumerable<Reading>> GetReadingsBySubmitterIdAsync(string submitterId);
    }
}