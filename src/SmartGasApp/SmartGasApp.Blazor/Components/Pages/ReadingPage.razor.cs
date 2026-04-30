using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;

using Radzen;

using SmartGasApp.Blazor.Data;
using SmartGasApp.Blazor.Repository;
using SmartGasApp.Blazor.Repository.Interface;
using SmartGasApp.Blazor.Shared;

using System.Diagnostics.Metrics;
using System.Security.Claims;

namespace SmartGasApp.Blazor.Components.Pages;

public partial class ReadingPage
{
    private ReadingFormModel ReadingModel = new();

    private List<GasMeter> GasMetersOfUser = new();

    private string _userId = String.Empty;

    [Inject]
    public AuthenticationStateProvider AuthStateProvider { get; set; } = default!;

    [Inject]
    public IGasMeterRepository GasMeterRepository { get; set; } = default!;

    [Inject]
    public IReadingRepository ReadingRepository { get; set; } = default!;

    [Inject]
    public DialogService DialogService { get; set; } = default!;

    [Inject]
    public NotificationService NotificationService { get; set; } = default!;

    protected override async Task OnInitializedAsync()
    {
        var authState = await AuthStateProvider.GetAuthenticationStateAsync();
        _userId = authState.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if ( !string.IsNullOrEmpty(_userId) )
        {
            var meters = await GasMeterRepository.GetGasMetersByCustomerIdAsync(_userId);
            GasMetersOfUser = meters.ToList();
        }
    }

    private async Task HandleSubmit()
    {
        try
        {
            var pendings = await ReadingRepository.GetPendingReadingsAsync();
            var hasPending = pendings.Where(r => r.GasMeterId == ReadingModel.MeterId).Any();

            if ( hasPending )
            {
                await DialogService.Alert(
                    "Ehhez a gázórához már folyamatban van egy bejelentés ellenőrzése!",
                    "Feldolgozás alatt",
                    new AlertOptions()
                    {
                        OkButtonText = "Ok",
                        CssClass = "custom-blured-dialog"
                    });
                return;
            }

            var reportedGasMeter = await GasMeterRepository.GetByIdAsync(ReadingModel.MeterId);

            if ( ReadingModel.Value <= reportedGasMeter.InitialReading )
            {
                await DialogService.Alert(
                    "A bejelentett érték alacsonyabb, mint a jelenlegi",
                    "Érvénytelen érték",
                    new AlertOptions()
                    {
                        OkButtonText = "Ok",
                        CssClass = "custom-blured-dialog"
                    });
                return;
            }

            var readingToSave = new Reading
            {
                Id = Guid.NewGuid(),
                ReadingDate = DateTime.Now,
                Value = ReadingModel.Value,
                Status = ReadingStatus.Pending,
                GasMeterId = ReadingModel.MeterId,
                SubmitterId = _userId
            };

            await ReadingRepository.AddAsync(readingToSave);

            NotificationService.Notify(new NotificationMessage
            {
                Severity = NotificationSeverity.Success,
                Summary = "Sikeres beküldés",
                Detail = $"A(z) {ReadingModel.Value} m3 érték rögzítve lett.",
                Duration = 4000
            });

            ReadingModel = new ReadingFormModel { MeterId = ReadingModel.MeterId };
        }
        catch ( Exception ex )
        {
            Console.WriteLine($"Hiba történt: {ex.Message}");
            NotificationService.Notify(new NotificationMessage
            {
                Severity = NotificationSeverity.Error,
                Summary = "Hiba történt",
                Detail = "Nem sikerült menteni az adatokat. Kérjük, próbálja újra később!",
                Duration = 6000
            });
        }
    }
}