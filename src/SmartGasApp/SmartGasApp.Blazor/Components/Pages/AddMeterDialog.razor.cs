using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;

using Radzen;

using SmartGasApp.Blazor.Data;
using SmartGasApp.Blazor.Repository;
using SmartGasApp.Blazor.Repository.Interface;
using SmartGasApp.Blazor.Shared;

using System.Security.Claims;

namespace SmartGasApp.Blazor.Components.Pages;
    public partial class AddMeterDialog : ComponentBase
    {
        [Inject]
        public DialogService DialogService { get; set; } = default!;

        [Inject]
        public IAddressRepository AddressRepository { get; set; } = default!;

        private string _userId = String.Empty;

        [Inject]
        public AuthenticationStateProvider AuthStateProvider { get; set; } = default!;

        private MeterViewModel model = new();
        private List<Address> addresses = new();

        protected override async Task OnInitializedAsync()
        {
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
            DialogService.Close(model);
        }

        private void Cancel()
        {
            DialogService.Close(null);
        }
    }
