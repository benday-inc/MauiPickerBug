using Foundation;

namespace MauiPickerBug.CustomPickerUi;

// Required by the macOS/Mac Catalyst 27 SDK, which terminates apps that
// don't adopt the UIScene lifecycle.
[Register("SceneDelegate")]
public class SceneDelegate : MauiUISceneDelegate
{
}
