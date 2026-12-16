using System.Text.RegularExpressions;
using Microsoft.Playwright;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace GitHackforFun.MineKeeper.BrowserTests;

[TestClass]
public sealed class MineKeeperBrowserTests
{
    private static IPlaywright _playwright = null!;
    private IBrowser _browser = null!;
    private IPage _page = null!;
    private static string BaseUrl => Environment.GetEnvironmentVariable("MINEKEEPER_BASE_URL")
        ?? "http://127.0.0.1:5178/";

    [ClassInitialize]
    public static async Task InitializeClass(TestContext _)
    {
        _playwright = await Playwright.CreateAsync();
    }

    [ClassCleanup]
    public static void CleanupClass() => _playwright?.Dispose();

    [TestInitialize]
    public async Task Initialize()
    {
        _browser = await _playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions { Headless = true });
        _page = await _browser.NewPageAsync(new BrowserNewPageOptions
        {
            ViewportSize = new ViewportSize { Width = 1280, Height = 900 }
        });
        await _page.GotoAsync(BaseUrl);
        await _page.GetByRole(AriaRole.Heading, new() { Name = "Mine Keeper" }).WaitForAsync();
        await _page.Locator(".board button").First.WaitForAsync();
    }

    [TestCleanup]
    public async Task Cleanup()
    {
        if (_browser is not null)
            await _browser.CloseAsync();
    }

    [TestMethod]
    public async Task FlagModePlacesAndRemovesOnlyTheRequestedMarker()
    {
        var firstCell = _page.Locator(".board button").First;
        var flagMode = _page.Locator(".mode-button");
        var flagAction = _page.Locator(".flag-action-button");

        Assert.AreEqual("Place flag", await flagAction.InnerTextAsync());
        await flagMode.ClickAsync();
        await firstCell.ClickAsync();
        StringAssert.Contains(await firstCell.GetAttributeAsync("aria-label") ?? "", "marked as a hazard");
        await flagAction.ClickAsync();
        Assert.AreEqual("Remove flag", await flagAction.InnerTextAsync());
        await firstCell.ClickAsync();
        StringAssert.Contains(await firstCell.GetAttributeAsync("aria-label") ?? "", "hidden");
    }

    [TestMethod]
    public async Task ExplicitFlagActionsRejectTheOppositeTileState()
    {
        var firstCell = _page.Locator(".board button").First;
        var secondCell = _page.Locator(".board button").Nth(1);
        var flagMode = _page.Locator(".mode-button");
        var flagAction = _page.Locator(".flag-action-button");
        var message = _page.Locator(".console-foot [role='status']");

        await flagMode.ClickAsync();
        await firstCell.ClickAsync();
        await firstCell.ClickAsync();
        StringAssert.Contains(await message.InnerTextAsync(), "already marked");

        await flagAction.ClickAsync();
        await secondCell.ClickAsync();
        StringAssert.Contains(await message.InnerTextAsync(), "No flag on that tile");
        StringAssert.Contains(await secondCell.GetAttributeAsync("aria-label") ?? "", "hidden");
    }

    [TestMethod]
    public async Task ResetAndNewSurveyRestorePlaceFlagAction()
    {
        var flagAction = _page.Locator(".flag-action-button");
        await flagAction.ClickAsync();
        Assert.AreEqual("Remove flag", await flagAction.InnerTextAsync());

        await _page.GetByRole(AriaRole.Button, new() { Name = "↻ Reset field" }).ClickAsync();
        Assert.AreEqual("Place flag", await flagAction.InnerTextAsync());

        await flagAction.ClickAsync();
        await _page.GetByRole(AriaRole.Button, new() { Name = "Recruit" }).ClickAsync();
        Assert.AreEqual("Place flag", await flagAction.InnerTextAsync());
        StringAssert.Contains(await _page.Locator(".board").GetAttributeAsync("aria-label") ?? "", "9 columns by 9 rows");
    }

    [TestMethod]
    public async Task BoardSupportsNativeKeyboardActivationAtMobileViewport()
    {
        await _page.SetViewportSizeAsync(390, 844);
        var firstCell = _page.Locator(".board button").First;
        await firstCell.FocusAsync();
        await _page.Keyboard.PressAsync("Enter");

        await _page.WaitForFunctionAsync(
            "() => !document.querySelector('.board button')?.getAttribute('aria-label')?.includes('hidden')");
        Assert.IsTrue(await firstCell.IsVisibleAsync());
        Assert.IsTrue(await _page.GetByRole(AriaRole.Heading, new() { Name = "Mine Keeper" }).IsVisibleAsync());
    }
}
