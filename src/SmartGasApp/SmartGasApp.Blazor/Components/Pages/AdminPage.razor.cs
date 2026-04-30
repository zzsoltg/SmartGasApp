using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

using Radzen;

using SmartGasApp.Blazor.Data;
using SmartGasApp.Blazor.Repository.Interface;

namespace SmartGasApp.Blazor.Components.Pages;

public partial class AdminPage
{
    [Inject]
    public DialogService DialogService { get; set; } = default!;

    [Inject]
    public IReadingRepository ReadingRepository { get; set; } = default!;

    [Inject]
    public UserManager<ApplicationUser> UserManager { get; set; } = default!;

    private int _pendingReadingsCount = 0;
    private int _usersCount = 0;

    protected override async Task OnInitializedAsync()
    {
        await LoadDataAsync();
    }

    // Külön metódus az adatok frissítésére
    private async Task LoadDataAsync()
    {
        var pendingReadings = await ReadingRepository.GetPendingReadingsAsync();
        _pendingReadingsCount = pendingReadings.Count();
        _usersCount = await UserManager.Users.CountAsync();

        // Értesítjük a UI-t, hogy újra kell rajzolnia magát a friss számokkal
        StateHasChanged();
    }

    public async Task OnListReadings()
    {
        // Elmentjük a Dialog eredményét (await-eljük, amíg be nem zárul)
        var result = await DialogService.OpenAsync<AdminReadingDialog>("Bejelentések listázása",
                new Dictionary<string, object>(),
                new DialogOptions()
                {
                    Width = "800px",
                    CssClass = "custom-blured-dialog"
                });

        // Ha a dialog bezárult (és true-val tért vissza, mert nyomtak egy gombot), frissítjük az adatokat
        if ( result is bool wasModified && wasModified )
        {
            await LoadDataAsync();
        }
    }

    public async Task OnListUsers()
    {
        await DialogService.OpenAsync<AdminListUsersDialog>("Felhasználók listázása",
                new Dictionary<string, object>(),
                new DialogOptions()
                {
                    Width = "800px",
                    CssClass = "custom-blured-dialog"
                });
    }
}