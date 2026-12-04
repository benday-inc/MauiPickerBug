using Microsoft.Maui.Dispatching;

namespace MauiPickerBug.UnitTests;

/// <summary>
/// Synchronous dispatcher so MAUI BindableObjects can be created outside a running app.
/// </summary>
public sealed class TestDispatcherProvider : IDispatcherProvider
{
    private static readonly TestDispatcher _instance = new();

    public static void Install() => DispatcherProvider.SetCurrent(new TestDispatcherProvider());

    public IDispatcher? GetForCurrentThread() => _instance;

    private sealed class TestDispatcher : IDispatcher
    {
        public bool IsDispatchRequired => false;
        public bool Dispatch(Action action) { action(); return true; }
        public bool DispatchDelayed(TimeSpan delay, Action action) { action(); return true; }
        public IDispatcherTimer CreateTimer() => throw new NotSupportedException();
    }
}
