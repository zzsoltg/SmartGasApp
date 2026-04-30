using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;

using SmartGasApp.Blazor.Data;
using SmartGasApp.Blazor.Repository;
using SmartGasApp.Blazor.Repository.Interface;
using SmartGasApp.Blazor.Utility;

using System.Security.Claims;

namespace SmartGasApp.Blazor.Components.Pages;

public partial class HistoryPage
{
    private List<HistoryRecord> History { get; set; } = new();
    private string _userId = String.Empty;

    [Inject]
    public AuthenticationStateProvider AuthStateProvider { get; set; } = default!;

    [Inject]
    public IReadingRepository ReadingRepository { get; set; } = default!;

    [Inject]
    public IGasMeterRepository GasMeterRepository { get; set; } = default!;

    protected override async Task OnInitializedAsync()
    {
        var authState = await AuthStateProvider.GetAuthenticationStateAsync();
        _userId = authState.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if ( !string.IsNullOrEmpty(_userId) )
        {
            var readings = await ReadingRepository.GetReadingsBySubmitterIdAsync(_userId);
            var top5Readings = readings
                .OrderByDescending(r => r.ReadingDate)
                .Take(5);

            History = top5Readings.Select(reading => new HistoryRecord
            {
                Date = reading.ReadingDate,
                MeterId = reading.GasMeter?.SerialNumber ?? "Ismeretlen",
                Value = reading.Value,
                Status = StatusConverter(reading.Status)
            }).ToList();
        }
    }

    public string StatusConverter(ReadingStatus status)
    {
        if (status == ReadingStatus.Pending)
            return SD.Status_Pending;
        if (status == ReadingStatus.Approved)
            return SD.Status_Approved;
        if (status == ReadingStatus.Rejected)
            return SD.Status_Rejected;
        return "";
    }
}
