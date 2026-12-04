using System.Runtime.InteropServices;
using OpenQA.Selenium;
using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.Mac;
using OpenQA.Selenium.Support.UI;

namespace MauiPickerBug.UiTests;

/// <summary>
/// Drives the "Item List" / "Selected Item" section of the app the way a user would:
/// click list items and check that each item's picker still shows its selection.
///
/// Item 1 (Apple) and Item 2 (Banana) start with picker selections; Item 3 has none. Clicking Item 3 and then
/// going back to Item 1 / Item 2 is what wipes their selections with the MAUI Picker
/// (dotnet/maui#26532).
/// </summary>
public abstract class PickerSelectionTestsBase
{
    protected MacDriver Driver = null!;

    protected abstract string ProjectName { get; }
    protected abstract string BundleId { get; }

    /// <summary>Returns the text currently shown by the picker in the "Selected Item" section.</summary>
    protected abstract string ReadDetailPickerText();

    [SetUp]
    public void LaunchApp()
    {
        var appPath = FindAppBundle(ProjectName);

        var options = new AppiumOptions
        {
            PlatformName = "Mac",
            AutomationName = "Mac2"
        };
        options.AddAdditionalAppiumOption("bundleId", BundleId);
        options.AddAdditionalAppiumOption("appPath", appPath);

        Driver = new MacDriver(AppiumServer.Url, options, TimeSpan.FromMinutes(3));
    }

    [TearDown]
    public void CloseApp()
    {
        try
        {
            Driver?.ExecuteScript("macos: terminateApp", new Dictionary<string, object> { ["bundleId"] = BundleId });
        }
        catch (WebDriverException)
        {
            // app already gone
        }

        Driver?.Quit();
        Driver?.Dispose();
    }

    [Test]
    public void SelectingItemWithoutPickerSelection_DoesNotWipeOtherItemsPickerSelections()
    {
        SelectListItem("Item 1");
        Assert.That(ReadDetailPickerText(), Is.EqualTo("Apple"), "Initial state for Item 1");

        SelectListItem("Item 2");
        Assert.That(ReadDetailPickerText(), Is.EqualTo("Banana"), "Initial state for Item 2");

        // The trigger: show an item whose picker has no selection.
        SelectListItem("Item 3");

        SelectListItem("Item 1");
        var item1 = ReadDetailPickerText();
        var item1Readout = ReadDetailReadout();

        SelectListItem("Item 2");
        var item2 = ReadDetailPickerText();
        var item2Readout = ReadDetailReadout();

        var status = FindByPredicate("identifier == 'BugStatus'").GetAttribute("label");
        var log = Driver.FindElements(MobileBy.IosNSPredicate("elementType == 48 AND label CONTAINS '→ null'"))
            .Select(e => e.GetAttribute("label"));
        var banner = $"{status}{Environment.NewLine}{string.Join(Environment.NewLine, log)}";

        Assert.Multiple(() =>
        {
            Assert.That(status, Does.StartWith("✅"), $"Status banner:{Environment.NewLine}{banner}");
            Assert.That(item1, Is.EqualTo("Apple"), $"Item 1's picker box shows the wrong value ({item1Readout})");
            Assert.That(item2, Is.EqualTo("Banana"), $"Item 2's picker box shows the wrong value ({item2Readout})");
            Assert.That(ListItemText("Item 1"), Is.EqualTo("Item 1 — Apple"), "Item 1 list text");
            Assert.That(ListItemText("Item 2"), Is.EqualTo("Item 2 — Banana"), "Item 2 list text");
        });
    }

    private string ReadDetailReadout() =>
        $"ViewModel.SelectedItem: {FindByPredicate("identifier == 'DetailViewModelValue'").GetAttribute("label")}, " +
        $"Picker.SelectedItem: {FindByPredicate("identifier == 'DetailControlValue'").GetAttribute("label")}";

    protected AppiumElement FindByPredicate(string predicate) =>
        Driver.FindElement(MobileBy.IosNSPredicate(predicate));

    private AppiumElement FindListItem(string itemName) =>
        FindByPredicate($"elementType == 48 AND label BEGINSWITH '{itemName} — '");

    private string ListItemText(string itemName) => FindListItem(itemName).GetAttribute("label");

    private void SelectListItem(string itemName)
    {
        FindListItem(itemName).Click();

        // Wait until the detail view shows the clicked item.
        new WebDriverWait(Driver, TimeSpan.FromSeconds(10)).Until(_ =>
            FindByPredicate("identifier == 'DetailItemName'").GetAttribute("label") == itemName);
    }

    private static string FindAppBundle(string projectName)
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir != null && !File.Exists(Path.Combine(dir.FullName, "MauiPickerBug.sln")))
        {
            dir = dir.Parent;
        }

        Assert.That(dir, Is.Not.Null, "Could not find the repository root (MauiPickerBug.sln).");

        var rid = RuntimeInformation.OSArchitecture == Architecture.Arm64 ? "maccatalyst-arm64" : "maccatalyst-x64";
        var appPath = Path.Combine(dir!.FullName, "src", projectName, "bin", "Debug", "net11.0-maccatalyst", rid, $"{projectName}.app");

        Assert.That(Directory.Exists(appPath), Is.True, $"App bundle not found at {appPath}. Build the solution first.");
        return appPath;
    }
}
