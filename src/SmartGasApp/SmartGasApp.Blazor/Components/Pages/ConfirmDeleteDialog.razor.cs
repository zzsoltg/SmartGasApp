using Microsoft.AspNetCore.Components;
using Radzen;

namespace SmartGasApp.Blazor.Components.Pages
{
    public partial class ConfirmDeleteDialog : ComponentBase
    {
        [Inject]
        public DialogService DialogService { get; set; } = default!;

        private void Confirm()
        {
            DialogService.Close(true);
        }

        private void Cancel()
        {
            DialogService.Close(false);
        }
    }
}
