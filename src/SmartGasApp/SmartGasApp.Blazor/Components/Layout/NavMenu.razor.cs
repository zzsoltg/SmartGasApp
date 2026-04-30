using Microsoft.AspNetCore.Components;

namespace SmartGasApp.Blazor.Components.Layout
{
    public partial class NavMenu : ComponentBase
    {
        private bool collapseNavMenu = true;

        private string? NavMenuCssClass => collapseNavMenu ? "collapsed" : null;

        private void ToggleNavMenu()
        {
            collapseNavMenu = !collapseNavMenu;
        }

        private void CloseNavMenu()
        {
            collapseNavMenu = true;
        }
    }
}
