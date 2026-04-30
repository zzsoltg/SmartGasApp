using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;

using Radzen;

using SmartGasApp.Blazor.Data;

using SmartGasApp.Blazor.Repository;
using SmartGasApp.Blazor.Repository.Interface;
using SmartGasApp.Blazor.Shared;

using System.Security.Claims;

namespace SmartGasApp.Blazor.Components.Pages;

public partial class EditMeterDialog : ComponentBase
{
    [Inject]
    public DialogService DialogService { get; set; } = default!;

    [Parameter]
    public MeterViewModel Meter { get; set; } = default!;

    private MeterViewModel model = new();

    [Inject]
    public IAddressRepository AddressRepository { get; set; } = default!;

    private string _userId = String.Empty;

    [Inject]
    public AuthenticationStateProvider AuthStateProvider { get; set; } = default!;

    private List<Address> addresses = new();


    protected override async Task OnInitializedAsync()
    {
        if ( Meter != null )
        {
            model.Location = Meter.Location;
            model.SerialNumber = Meter.SerialNumber;
            model.CurrentRead = Meter.CurrentRead;
            model.AddressId = Meter.AddressId;
        }

        var authState = await AuthStateProvider.GetAuthenticationStateAsync();
        _userId = authState.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if ( !string.IsNullOrEmpty(_userId) )
        {
            var userAddresses = await AddressRepository.GetAddressesByCustomerIdAsync(_userId);
            addresses = userAddresses.ToList();
        }
    }

    private void Save()
    {
        model.Address = addresses.FirstOrDefault(a => a.Id == model.AddressId);
        DialogService.Close(model);
    }

    private void Cancel()
    {
        DialogService.Close(null);
    }
}
