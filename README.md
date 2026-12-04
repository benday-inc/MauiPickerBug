# MauiPickerBug
A minimal reproduction of a .NET MAUI `Picker` defect: **changing a Picker's `BindingContext` writes `null` back through its TwoWay `SelectedItem` binding and wipes out selections the user already made.**

[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](https://opensource.org/licenses/MIT)
[![.NET 11](https://img.shields.io/badge/.NET-11-512BD4.svg)](https://dotnet.microsoft.com/)
[![MAUI 11.0.10](https://img.shields.io/badge/.NET%20MAUI-11.0.10%20still%20affected-red.svg)](https://www.nuget.org/packages/Microsoft.Maui.Controls/11.0.10)
[![Upstream issue](https://img.shields.io/badge/dotnet%2Fmaui-%2326532-blue.svg)](https://github.com/dotnet/maui/issues/26532)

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

### Steps to reproduce

The `MauiPickerBug.Ui` app has a list of items. Each item has its own `PickerViewModel` with its own `Items` and `SelectedItem`. *Item 1*, *Item 2*, and *Item 3* start with a picker selection. *Item -1* and *Item 0* start with none. The "Selected Item" section at the bottom is bound to the item that's selected in the list:

```xml
<Picker BindingContext="{Binding PickerViewModelInstance}"
        ItemsSource="{Binding Items}"
        SelectedItem="{Binding SelectedItem, Mode=TwoWay}"
        ItemDisplayBinding="{Binding Text}" />
```

1. Run `MauiPickerBug.Ui`.
2. Click **Item 1**. The picker shows *Picker Item 1 Text*. ✅
3. Click **Item 2**. The picker shows *Picker Item 2 Text*. ✅
4. Click **Item -1**, an item with no picker selection.
5. Click **Item 1** again, then **Item 2** again.

**Expected:** Item 1 and Item 2 still show their picker selections.  
**Actual:** Their selections are gone. The picker is empty and the list shows `(no selection)`. The `null` was written into those items' view models, so the data is lost, not just the display.

| Starting state | After clicking around the list |
| --- | --- |
| ![Starting state: Items 1-3 have picker selections](docs/images/before.png) | ![After changing the selection: the picker values are wiped](docs/images/after.png) |

### Minimal repro (no UI needed)

The wipe happens in MAUI's cross-platform `Picker` code, so you can reproduce it in a plain unit test (see [`PickerBindingContextTests.cs`](test/MauiPickerBug.UnitTests/PickerBindingContextTests.cs)):

```csharp
var item1 = new PickerViewModel(); item1.Populate(selectedItem: 1);
var item2 = new PickerViewModel(); item2.Populate(selectedItem: 2);
var noSelection = new PickerViewModel(); noSelection.Populate();

var picker = new Picker { ItemDisplayBinding = new Binding("Text") };
picker.SetBinding(Picker.ItemsSourceProperty, "Items");
picker.SetBinding(Picker.SelectedItemProperty, "SelectedItem", BindingMode.TwoWay);

foreach (var context in new[] { item1, item2, noSelection, item1, item2, item1 })
{
    picker.BindingContext = context;
}

// FAILS: selections have been overwritten with null
Assert.Equal("Picker Item 1 Text", item1.SelectedItem?.Text);
Assert.Equal("Picker Item 2 Text", item2.SelectedItem?.Text);
```

### Affected versions

| Microsoft.Maui.Controls | Result of the sequence above |
| --- | --- |
| 10.0.20 | ❌ Item 1 **and** Item 2 selections wiped |
| 10.0.130 (latest 10.x as of Dec 2026) | ❌ Item 2 selection wiped. The behavior changed, but it's still broken. |
| 11.0.0 | ❌ Item 1 **and** Item 2 selections wiped |
| 11.0.10 (latest 11.x as of Dec 2026) | ❌ Item 2 selection wiped in the unit test. In the Mac Catalyst app, Item 1 and Item 2 are both wiped. |

Tested with the unit tests on .NET 10 (10.x, `master` branch) and .NET 11 (11.x, `dotnet11` branch), and with the Appium UI tests on Mac Catalyst (macOS 27 / Xcode 27.2), and in platform-independent unit tests. The upstream reports below confirm it on Android, iOS, and Windows too.

## Existing GitHub Issues

| Issue | Status | Notes |
| --- | --- | --- |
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
| `src/MauiPickerBug.Ui` | Mac Catalyst app using the stock MAUI `Picker`. **Shows the bug.** |
| `src/MauiPickerBug.CustomPickerUi` | The same app using `CustomPicker`. **Works correctly.** |
| `src/MauiPickerBug.Controls` | The `CustomPicker` workaround control |
| `test/MauiPickerBug.UnitTests` | xUnit tests that reproduce the bug without a UI |
| `test/MauiPickerBug.UiTests` | [Appium](https://appium.io) (mac2 driver) NUnit tests that click through both apps |

Tests named `MauiPicker*` (UI test category `KnownBug`) **are expected to fail** until the defect is fixed in MAUI. The `CustomPicker*` tests use the same bindings with the workaround and pass.

## Running the Repro

### Prerequisites
- .NET 11 SDK from https://dotnet.microsoft.com/ with the Mac Catalyst MAUI workload (`sudo dotnet workload install maui-maccatalyst maui-tizen`)
- Xcode 27.2 (for Mac Catalyst; .NET 11 requires Mac Catalyst 17.0 or later)

> The `master` branch targets .NET 10 / MAUI 10.x. This `dotnet11` branch targets .NET 11 / MAUI 11.x.

### Apps
```bash
dotnet build MauiPickerBug.sln
open src/MauiPickerBug.Ui/bin/Debug/net11.0-maccatalyst/maccatalyst-arm64/MauiPickerBug.Ui.app
open src/MauiPickerBug.CustomPickerUi/bin/Debug/net11.0-maccatalyst/maccatalyst-arm64/MauiPickerBug.CustomPickerUi.app
```

### Unit tests
```bash
dotnet test test/MauiPickerBug.UnitTests

# check another MAUI release (sets the version for every project via Directory.Build.props)
dotnet test test/MauiPickerBug.UnitTests -p:MauiVersion=11.0.0
```

### UI tests (Mac Catalyst)
One-time setup:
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
The app projects adopt the UIScene lifecycle (`SceneDelegate` + `UIApplicationSceneManifest`), which the macOS 27 SDK requires. On .NET 11 the Mac Catalyst workload supports Xcode 27.2 directly. The .NET 10 version on `master` also has to set `ValidateXcodeVersion=false`.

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
