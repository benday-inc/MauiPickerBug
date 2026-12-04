namespace MauiPickerBug.UiTests;

/// <summary>
/// MauiPickerBug.CustomPickerUi uses the CustomPicker workaround with the same bindings. Should pass.
/// </summary>
[TestFixture]
public class CustomPickerTests : PickerSelectionTestsBase
{
    protected override string ProjectName => "MauiPickerBug.CustomPickerUi";
    protected override string BundleId => "com.companyname.mauipickerbug.custompickerui";

    // CustomPicker shows the selection as its button's text ("(no selection)" when empty).
    protected override string ReadDetailPickerText()
    {
        var text = FindByPredicate("identifier == 'CustomPickerButton'").GetAttribute("label") ?? string.Empty;
        return text == "(no selection)" ? string.Empty : text;
    }
}
