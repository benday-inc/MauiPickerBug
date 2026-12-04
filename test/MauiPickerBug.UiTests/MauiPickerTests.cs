namespace MauiPickerBug.UiTests;

/// <summary>
/// MauiPickerBug.Ui uses the stock MAUI Picker. EXPECTED TO FAIL until dotnet/maui#26532 is fixed.
/// </summary>
[TestFixture]
[Category("KnownBug")]
public class MauiPickerTests : PickerSelectionTestsBase
{
    protected override string ProjectName => "MauiPickerBug.Ui";
    protected override string BundleId => "com.companyname.mauipickerbug.ui";

    // MAUI Picker renders as a text field on Mac Catalyst; its value is the selected item's text.
    protected override string ReadDetailPickerText() =>
        FindByPredicate("identifier == 'DetailPicker'").GetAttribute("value") ?? string.Empty;
}
