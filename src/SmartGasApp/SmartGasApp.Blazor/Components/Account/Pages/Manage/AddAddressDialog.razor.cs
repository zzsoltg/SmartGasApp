using Microsoft.AspNetCore.Components;
using Radzen;

namespace SmartGasApp.Blazor.Components.Account.Pages.Manage;

public partial class AddAddressDialog : ComponentBase
{
    [Inject]
    public DialogService DialogService { get; set; } = default!;

    public AddressDialogModel model = new();

    private void Save()
    {
        DialogService.Close(model);
    }

    private void Cancel()
    {
        DialogService.Close(null);
    }

    public class AddressDialogModel
    {
        public string Country { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string ZIPCode { get; set; } = string.Empty;
        public string Details { get; set; } = string.Empty;
    }
}
