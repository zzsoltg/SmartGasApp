using Microsoft.EntityFrameworkCore;

using SmartGasApp.Blazor.Data;
using SmartGasApp.Blazor.Repository.Interface;

namespace SmartGasApp.Blazor.Repository;
    public class ReadingRepository : Repository<Reading>, IReadingRepository
    {
        // Konstruktor átalakítása
        public ReadingRepository(IDbContextFactory<ApplicationDbContext> dbFactory) : base(dbFactory)
        {
        }

        public async Task<IEnumerable<Reading>> GetReadingsByGasMeterIdAsync(Guid gasMeterId)
        {
            // Lokális kontextus nyitása
            using var context = await DbFactory.CreateDbContextAsync();

            return await context.Readings
                .Where(r => r.GasMeterId == gasMeterId)
                .OrderByDescending(r => r.ReadingDate)
                .AsNoTracking() // Olvasási művelet optimalizálása
                .ToListAsync();
        }

        public async Task<IEnumerable<Reading>> GetPendingReadingsAsync()
        {
            using var context = await DbFactory.CreateDbContextAsync();

            return await context.Readings
                .Include(r => r.GasMeter)
                .Include(r => r.Submitter)
                .Where(r => r.Status == ReadingStatus.Pending) // Feltételezem, a ReadingStatus egy enum
                .OrderBy(r => r.ReadingDate)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<IEnumerable<Reading>> GetReadingsBySubmitterIdAsync(string submitterId)
        {
            using var context = await DbFactory.CreateDbContextAsync();

            return await context.Readings
                .Include(r => r.GasMeter)
                .Where(r => r.SubmitterId == submitterId)
                .OrderByDescending(r => r.ReadingDate)
                .AsNoTracking()
                .ToListAsync();
        }
    }