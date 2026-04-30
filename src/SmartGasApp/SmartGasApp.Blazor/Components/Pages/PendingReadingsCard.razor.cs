using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;

using SmartGasApp.Blazor.Repository;
using SmartGasApp.Blazor.Data;
using SmartGasApp.Blazor.Repository.Interface;

using System.Security.Claims;
namespace SmartGasApp.Blazor.Components.Pages;

public partial class PendingReadingsCard
{
    private List<ReadingViewModel> PendingReadings { get; set; } = new();

    private string _userId = String.Empty;

    [Inject]
    public AuthenticationStateProvider AuthStateProvider { get; set; } = default!;

    [Inject]
    public IReadingRepository ReadingRepository { get; set; } = default!;

    protected override async Task OnInitializedAsync()
    {
        var authState = await AuthStateProvider.GetAuthenticationStateAsync();
        _userId = authState.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if ( !string.IsNullOrEmpty(_userId) )
        {
            var readings = await ReadingRepository.GetReadingsBySubmitterIdAsync(_userId);
            var pendingReadings = readings.Where(x => x.Status == ReadingStatus.Pending);

            foreach (var reading in pendingReadings)
            {
                PendingReadings.Add(
                    new ReadingViewModel
                    {
                        SerialNumber = reading.GasMeter.SerialNumber,
                        Value = reading.Value,
                        Date = reading.ReadingDate
                    }
                    );
            }
        }
    }
}
