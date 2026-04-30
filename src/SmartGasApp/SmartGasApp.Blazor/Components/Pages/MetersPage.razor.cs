using Microsoft.AspNetCore.Components;
using Radzen;
using System.Collections.Generic;
using System.Threading.Tasks;
using SmartGasApp.Blazor.Data;
using SmartGasApp.Blazor.Repository.Interface;
using Microsoft.AspNetCore.Components.Authorization;
using System.Security.Claims;
using System.Linq;
using SmartGasApp.Blazor.Shared;

namespace SmartGasApp.Blazor.Components.Pages;

public partial class MetersPage : ComponentBase
{
    [Inject]
    public DialogService DialogService { get; set; } = default!;

    [Inject]
    public IGasMeterRepository GasMeterRepository { get; set; } = default!;

    [Inject]
    public IAddressRepository AddressRepository { get; set; } = default!;

    [Inject]
    public AuthenticationStateProvider AuthStateProvider { get; set; } = default!;

    private List<MeterViewModel> Meters { get; set; } = new();
    private string _userId = String.Empty;

    protected override async Task OnInitializedAsync()
    {
        var authState = await AuthStateProvider.GetAuthenticationStateAsync();
        _userId = authState.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if ( !string.IsNullOrEmpty(_userId) )
        {
            var meters = await GasMeterRepository.GetGasMetersByCustomerIdAsync(_userId);
            Meters = meters.Select(m => new MeterViewModel
            {
                Id = m.Id,
                Location = m.Location,
                SerialNumber = m.SerialNumber,
                CurrentRead = m.InitialReading,
                AddressId = m.AddressId,
                Address = m.Address
            }).ToList();
        }
    }

    private async Task OpenAddMeterDialog()
    {
        var result = await DialogService.OpenAsync<AddMeterDialog>("Új Gázóra Hozzáadása",
            new Dictionary<string, object>(),
            new DialogOptions()
            {
                Width = "400px",
                CssClass = "custom-blured-dialog"
            });

        if ( result is MeterViewModel newMeter )
        {

            var gasMeter = new GasMeter
            {
                Id = Guid.NewGuid(),
                CustomerId = _userId,
                AddressId = newMeter.AddressId,
                Location = newMeter.Location,
                SerialNumber = newMeter.SerialNumber,
                InitialReading = newMeter.CurrentRead,
                IsActive = true
            };

            await GasMeterRepository.AddAsync(gasMeter);
            newMeter.Id = gasMeter.Id;

            Meters.Add(newMeter);
            StateHasChanged();
        }
    }

    private async Task EditMeter(MeterViewModel meter)
    {
        var result = await DialogService.OpenAsync<EditMeterDialog>("Gázóra Szerkesztése",
            new Dictionary<string, object> { { "Meter", meter } },
            new DialogOptions()
            {
                Width = "400px",
                CssClass = "custom-blured-dialog"
            });

        if ( result is MeterViewModel updatedMeter )
        {
            var dbMeter = await GasMeterRepository.GetByIdAsync(meter.Id);
            if ( dbMeter != null )
            {
                dbMeter.Location = updatedMeter.Location;
                dbMeter.SerialNumber = updatedMeter.SerialNumber;
                dbMeter.InitialReading = updatedMeter.CurrentRead;
                dbMeter.AddressId = updatedMeter.AddressId;
                await GasMeterRepository.UpdateAsync(dbMeter);
            }

            meter.Location = updatedMeter.Location;
            meter.SerialNumber = updatedMeter.SerialNumber;
            meter.CurrentRead = updatedMeter.CurrentRead;
            meter.AddressId = updatedMeter.AddressId;
            meter.Address = updatedMeter.Address;
            StateHasChanged();
        }
    }

    private async Task DeleteMeter(MeterViewModel meter)
    {
        var result = await DialogService.OpenAsync<ConfirmDeleteDialog>("Törlés",
            new Dictionary<string, object>(),
            new DialogOptions()
            {
                Width = "400px",
                CssClass = "custom-blured-dialog"
            });

        if ( result is bool confirmation && confirmation )
        {
            var dbMeter = await GasMeterRepository.GetByIdAsync(meter.Id);
            if ( dbMeter != null )
            {
                await GasMeterRepository.DeleteAsync(meter.Id);
            }

            Meters.Remove(meter);
            StateHasChanged();
        }
    }
}
