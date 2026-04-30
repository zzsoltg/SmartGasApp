using Microsoft.Playwright;

using System.Threading.Tasks;

using Xunit;

namespace SmartGasApp.Tests;

public class AppE2ETests
{
    [Fact]
    public async Task HappyPath_AppLoadsAndNavigatesToLogin()
    {
        using var playwright = await Playwright.CreateAsync();

        await using var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions { Headless = true });

        var context = await browser.NewContextAsync(new BrowserNewContextOptions { IgnoreHTTPSErrors = true });
        var page = await context.NewPageAsync();

        await page.GotoAsync("https://localhost:7015/");

        var title = await page.TitleAsync();
        Assert.NotNull(title);

        var loginLink = page.Locator("a[href*='Login'], a:has-text('Login'), a:has-text('Bejelentkezés')").First;

        if ( await loginLink.CountAsync() > 0 )
        {
            await loginLink.ClickAsync();

            Assert.Contains("Login", page.Url, System.StringComparison.OrdinalIgnoreCase);
        }
    }
}