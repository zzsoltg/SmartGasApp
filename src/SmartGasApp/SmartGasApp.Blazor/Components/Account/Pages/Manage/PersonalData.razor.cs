using Microsoft.AspNetCore.Identity;
using SmartGasApp.Blazor.Data;
using Microsoft.AspNetCore.Components;

namespace SmartGasApp.Blazor.Components.Account.Pages.Manage
{
    public partial class PersonalData
    {
        [Inject] private UserManager<ApplicationUser> UserManager { get; set; } = default!;
        [Inject] private IdentityRedirectManager RedirectManager { get; set; } = default!;

    
    [CascadingParameter]
    private HttpContext HttpContext { get; set; } = default!;
    
    protected override async Task OnInitializedAsync()
    {
        var user  = await UserManager.GetUserAsync(HttpContext.User);
        if (user is null)
        {
            RedirectManager.RedirectToInvalidUser(UserManager, HttpContext);
        }
    }
    
    }
}
