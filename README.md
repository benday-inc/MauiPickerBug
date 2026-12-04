# MauiPickerBug
A minimal reproduction of a .NET MAUI `Picker` defect: **changing a Picker's `BindingContext` writes `null` back through its TwoWay `SelectedItem` binding and wipes out selections the user already made.**

Reported as **[dotnet/maui#41308](https://github.com/dotnet/maui/issues/41308)**.

[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](https://opensource.org/licenses/MIT)
[![.NET 11](https://img.shields.io/badge/.NET-11-512BD4.svg)](https://dotnet.microsoft.com/)
[![MAUI 11.0.10](https://img.shields.io/badge/.NET%20MAUI-11.0.10%20still%20affected-red.svg)](https://www.nuget.org/packages/Microsoft.Maui.Controls/11.0.10)
[![Upstream issue](https://img.shields.io/badge/dotnet%2Fmaui-%2341308-blue.svg)](https://github.com/dotnet/maui/issues/41308)

Written by Benjamin Day  
Pluralsight Author | Microsoft MVP  
https://www.benday.com  
https://www.honestcheetah.com  
info@benday.com  
YouTube: https://www.youtube.com/@_benday  

> 📖 **New book:** [*Azure Cosmos DB for .NET Developers: From Document Thinking to Production Patterns*](https://a.co/d/0dYOd6D8) — It's the book on Cosmos DB for .NET developers! Document modeling with aggregate roots, hierarchical partition keys, request unit economics, Change Feed patterns, and a complete production case study — all in C# and ASP.NET Core.

## The Defect

When a `Picker` with a TwoWay `SelectedItem` binding gets a new `BindingContext`, it re-applies its `ItemsSource`. For a moment its current `SelectedItem` isn't in the new `ItemsSource`, so the Picker resets its selection to `null`. **The TwoWay binding then pushes that `null` into a view model**, which permanently erases a value the user picked.

This shows up in any master/detail UI where the detail view (and the Picker inside it) is re-bound to whichever item is selected. The most common case is a list where each row has its own picker value.

> **It's the Picker, not the list.** The list is only there to change the detail view's `BindingContext`, which is the trigger. The unit test below reproduces the bug with no list control at all. The bug also reproduced identically with `ListView` and `CollectionView`, and replacing only the `Picker` (with [`CustomPicker`](#workaround)) makes it go away. The sample targets .NET 11 / MAUI 11.0.10, uses `CollectionView`, and builds with no warnings (no obsolete APIs).

### Steps to reproduce

The `MauiPickerBug.Ui` app has three items. Each item has its own `PickerViewModel` with its own `Items` and `SelectedItem`:

| Item | Picker selection at startup |
| --- | --- |
| Item 1 | Apple |
| Item 2 | Banana |
| Item 3 | *(none)* |

The "Selected item" section is bound to the item that's selected in the list, so the Picker's `BindingContext` changes every time you click a different item:

```xml
<Picker BindingContext="{Binding Picker}"
        ItemsSource="{Binding Items}"
        SelectedItem="{Binding SelectedItem, Mode=TwoWay}"
        ItemDisplayBinding="{Binding Text}" />
```

1. Run `MauiPickerBug.Ui`.
2. Click **Item 1**. The picker shows *Apple*. ✅
3. Click **Item 2**. The picker shows *Banana*. ✅
4. Click **Item 3**, the item with no picker selection.
5. Click **Item 1** again, then **Item 2** again.

**Expected:** Item 1 still has *Apple* and Item 2 still has *Banana*.
**Actual:** two symptoms, both caused by the Picker reacting to the `BindingContext` change:

1. **Data loss.** One item's `SelectedItem` is overwritten with `null` in its view model. The value is gone, not just hidden.
2. **Blank display.** The picker box for the selected item is empty even though both `Picker.SelectedItem` and the view model still hold the correct value.

Which item gets wiped varies by MAUI version and click order. Every version we tested loses data.

### What the demo app shows

The app only observes; it doesn't change the Picker's bindings or block the null. `PickerViewModel` notices when a non-null `SelectedItem` is set to `null`. The repro steps only click items in the list and never touch the picker, and nothing in the app's code sets a selection to `null`, so any such change during the steps comes from the Picker.

- **Status banner:** green "No picker selections have been lost", or red "Bug reproduced" with a log such as `Item 1: "Apple" → null`.
- **List rows:** a wiped item turns red: `Item 1 — ⚠ WIPED (was Apple)`.
- **Detail readout:** under the picker, `ViewModel.SelectedItem` and `Picker.SelectedItem` show the underlying values, so a blank picker box over two filled-in values is the display symptom.

| MAUI Picker: before | MAUI Picker: after the steps | CustomPicker: after the same steps |
| --- | --- | --- |
| ![MAUI Picker app before: green banner, Item 1 Apple, Item 2 Banana](docs/images/maui-picker-before.png) | ![MAUI Picker app after: red banner, Item 2's Banana overwritten with null](docs/images/maui-picker-after.png) | ![CustomPicker app after the same steps: green banner, nothing lost](docs/images/custom-picker-after.png) |

The screenshots above are from Mac Catalyst. The same steps give the same result on Windows (Windows 11 26H2, MAUI 11.0.10):

| MAUI Picker on Windows: after the steps | CustomPicker on Windows: after the same steps |
| --- | --- |
| ![MAUI Picker app on Windows after: red banner, Item 2's Banana overwritten with null, picker box blank](docs/images/windows-maui-picker-after.png) | ![CustomPicker app on Windows after the same steps: green banner, Item 2 still Banana](docs/images/windows-custom-picker-after.png) |

### Minimal repro (no UI needed)

The wipe happens in MAUI's cross-platform `Picker` code, so a plain unit test reproduces it (see [`PickerBindingContextTests.cs`](test/MauiPickerBug.UnitTests/PickerBindingContextTests.cs)):

```csharp
var apple = new PickerViewModel(); apple.Populate("Apple");
var banana = new PickerViewModel(); banana.Populate("Banana");
var none = new PickerViewModel(); none.Populate();

var picker = new Picker { ItemDisplayBinding = new Binding("Text") };
picker.SetBinding(Picker.ItemsSourceProperty, "Items");
picker.SetBinding(Picker.SelectedItemProperty, "SelectedItem", BindingMode.TwoWay);

// Same as clicking Item 1 -> Item 2 -> Item 3 -> Item 1 -> Item 2
foreach (var context in new[] { apple, banana, none, apple, banana })
{
    picker.BindingContext = context;
}

// FAILS: a selection has been overwritten with null
Assert.Equal("Apple", apple.SelectedItem?.Text);
Assert.Equal("Banana", banana.SelectedItem?.Text);
```

### Affected versions

| Microsoft.Maui.Controls | Unit test result |
| --- | --- |
| 10.0.20 | ❌ two selections wiped\* |
| 10.0.130 (latest 10.x as of Dec 2026) | ❌ one selection wiped\* |
| 11.0.0 | ❌ Item 1's "Apple" → null |
| 11.0.10 (latest 11.x as of Dec 2026) | ❌ Item 2's "Banana" → null. In the Mac Catalyst and Windows apps, a selection is wiped and the picker box goes blank. |

\* Measured on the `dotnet10` branch (.NET 10) with an earlier version of the test, which used one extra click.

Tested with the unit tests and with Appium UI tests on Mac Catalyst (macOS 27 / Xcode 27.2). Also reproduced on Windows 11 26H2 (build 26300, .NET SDK 11.0.100, MAUI 11.0.10) with the unit tests and by clicking through both apps by hand. The upstream reports below confirm the bug on Android and iOS too.

## Existing GitHub Issues

| Issue | Status | Notes |
| --- | --- | --- |
| [dotnet/maui#41308](https://github.com/dotnet/maui/issues/41308): *Picker writes null into the previous/new BindingContext's SelectedItem (TwoWay) when its BindingContext changes, wiping user selections* | **Open**, filed Dec 2026 | **The issue for this repro.** Includes the unit test, results for 10.x and 11.x, and links to this repo. |
| [dotnet/maui#26532](https://github.com/dotnet/maui/issues/26532): *When changing BindingContext, the previously bound item can have its Picker.SelectedItem property changed!* | Closed (not planned), Oct 2026 | **The same defect.** Verified by the MAUI team on Android and Windows (MAUI 8.0 and 9.0). Closed because the reporter didn't respond to a "try the latest version" request, not because it was fixed. |
| [dotnet/maui#25842](https://github.com/dotnet/maui/issues/25842): *Pickers Inside CollectionView get SelectedItem Cleared on Scrolling* | **Open**, .NET 12 Planning | Same root cause, triggered by CollectionView cell recycling changing the BindingContext. |
| [dotnet/maui#25729](https://github.com/dotnet/maui/issues/25729): *Picker Selected item gets cleared in BindableLayout* | Closed (duplicate) | Reported as a regression in Microsoft.Maui.Controls 8.0.60. |
| [dotnet/maui#33170](https://github.com/dotnet/maui/issues/33170): *Picker in CollectionView sets previously bound value to null when the Item is recycled* | Closed (duplicate of #25842) | |
| [dotnet/maui#26653](https://github.com/dotnet/maui/issues/26653): *Picker value inside CollectionView resets when scrolling the page* | Closed (not planned) | |
| [dotnet/maui#26777](https://github.com/dotnet/maui/pull/26777): *Picker Selected item gets cleared in BindableLayout - Fix* | PR closed **without merging**, Mar 2026 | Proposed fix for #25729. |

## Workaround

[`CustomPicker`](src/MauiPickerBug.Controls/CustomPicker.xaml.cs) is a simple picker built from a `Button` and a `CollectionView`. It exposes `ItemsSource` and `SelectedItem` as plain bindable properties with no reset logic, so changing the `BindingContext` never writes back into a view model. `MauiPickerBug.CustomPickerUi` is the same app using `CustomPicker` with identical bindings, and the selections survive.

## What's in This Repo

| Project | Description |
| --- | --- |
| `src/MauiPickerBug.Api` | View models (no UI) |
| `src/MauiPickerBug.Ui` | Mac Catalyst and Windows app using the stock MAUI `Picker` (item list is a `CollectionView`). **Shows the bug.** |
| `src/MauiPickerBug.CustomPickerUi` | The same app using `CustomPicker`. **Works correctly.** |
| `src/MauiPickerBug.Controls` | The `CustomPicker` workaround control |
| `test/MauiPickerBug.UnitTests` | xUnit tests that reproduce the bug without a UI |
| `test/MauiPickerBug.UiTests` | [Appium](https://appium.io) (mac2 driver) NUnit tests that click through both apps. Mac only. |

Tests named `MauiPicker*` (UI test category `KnownBug`) **are expected to fail** until the defect is fixed in MAUI. The `CustomPicker*` tests use the same bindings with the workaround and pass.

## Running the Repro

### Prerequisites
- .NET 11 SDK from https://dotnet.microsoft.com/
- On macOS: the Mac Catalyst MAUI workload (`sudo dotnet workload install maui-maccatalyst maui-tizen`) and Xcode 27.2 (.NET 11 requires Mac Catalyst 17.0 or later)
- On Windows: the Windows MAUI workload (`dotnet workload install maui-windows`). The apps target `net11.0-windows10.0.19041.0` and run unpackaged.

> Branches: `master` is the current repro (.NET 11, `CollectionView`, no deprecated APIs). `dotnet11` is an earlier version on .NET 11 with the original `ListView` and UI. `dotnet10` is that earlier version on .NET 10 / MAUI 10.x.

### Apps
macOS:
```bash
dotnet build MauiPickerBug.sln
open src/MauiPickerBug.Ui/bin/Debug/net11.0-maccatalyst/maccatalyst-arm64/MauiPickerBug.Ui.app
open src/MauiPickerBug.CustomPickerUi/bin/Debug/net11.0-maccatalyst/maccatalyst-arm64/MauiPickerBug.CustomPickerUi.app
```

Windows (PowerShell):
```powershell
dotnet build src/MauiPickerBug.Ui -f net11.0-windows10.0.19041.0
dotnet build src/MauiPickerBug.CustomPickerUi -f net11.0-windows10.0.19041.0
src\MauiPickerBug.Ui\bin\Debug\net11.0-windows10.0.19041.0\win-x64\MauiPickerBug.Ui.exe
src\MauiPickerBug.CustomPickerUi\bin\Debug\net11.0-windows10.0.19041.0\win-x64\MauiPickerBug.CustomPickerUi.exe
```
`dotnet build MauiPickerBug.sln` also works on Windows if the `maccatalyst` workload is installed, because the solution build includes the `net11.0-maccatalyst` targets.

### Unit tests
These run on macOS and Windows:
```bash
dotnet test test/MauiPickerBug.UnitTests

# check another MAUI release (sets the version for every project via Directory.Build.props)
dotnet test test/MauiPickerBug.UnitTests -p:MauiVersion=11.0.0
```

### UI tests (Mac Catalyst)
These use Appium's mac2 driver and don't run on Windows. One-time setup:
```bash
npm i -g appium
appium driver install mac2
```
Grant Accessibility permission to your terminal or IDE if macOS asks. Then:
```bash
dotnet build MauiPickerBug.sln
dotnet test test/MauiPickerBug.UiTests
```
The tests start Appium automatically if it isn't already running on port 4723.

### Building with Xcode 27
The app projects adopt the UIScene lifecycle (`SceneDelegate` + `UIApplicationSceneManifest`), which the macOS 27 SDK requires. On .NET 11 the Mac Catalyst workload supports Xcode 27.2 directly. The .NET 10 version on the `dotnet10` branch also has to set `ValidateXcodeVersion=false`.

## Links & Resources

### NuGet libraries by Benjamin Day
- [Benday.Presentation](https://www.nuget.org/packages/Benday.Presentation/): MVVM toolkit for .NET MAUI (used in this repo)
- [Benday.Presentation.Controls](https://www.nuget.org/packages/Benday.Presentation.Controls/): ready-to-use .NET MAUI controls for MVVM apps built on Benday.Presentation
- [Benday.Common](https://www.nuget.org/packages/Benday.Common/): utility classes for .NET: domain model patterns, search and paging, JSON helpers, and more
- [Benday.CommandsFramework](https://www.nuget.org/packages/Benday.CommandsFramework/): a framework for building command-line (CLI) utilities in .NET
- [Benday.CosmosDb](https://www.nuget.org/packages/Benday.CosmosDb/): domain model and repository patterns for Azure Cosmos DB
- [Benday.AzureStorage](https://www.nuget.org/packages/Benday.AzureStorage/): simplified Azure Storage access: blob and table repositories, typed queue clients, and DI helpers
- [Benday.JsonUtilities](https://www.nuget.org/packages/Benday.JsonUtilities/) and [Benday.XmlUtilities](https://www.nuget.org/packages/Benday.XmlUtilities/): utilities for working with JSON and XML

### Tools by Benjamin Day
- [slnutil](https://www.nuget.org/packages/slnutil/) ([source](https://github.com/benday-inc/slnutil)): utilities for working with .NET solutions and projects
- [azdoutil](https://www.nuget.org/packages/azdoutil/) ([source](https://github.com/benday-inc/azdoutil)): Azure DevOps utilities, including Flow Metrics forecasting
- [githubutil](https://www.nuget.org/packages/githubutil/): utilities for working with GitHub Projects

## Suggestions, Problems, or Bugs?

*Found another way to trigger this? Know of a fix or a related issue? Let us know by submitting an issue https://github.com/benday-inc/MauiPickerBug/issues*. *Want to contribute? Submit a pull request.*

## License

MIT
