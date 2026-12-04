using System.Diagnostics;

namespace MauiPickerBug.UiTests;

/// <summary>
/// Uses an Appium server already listening on 127.0.0.1:4723, or starts one for the test run.
/// Set APPIUM_EXECUTABLE to override the appium command.
/// </summary>
[SetUpFixture]
public class AppiumServer
{
    public static readonly Uri Url = new("http://127.0.0.1:4723");

    private Process? _process;

    [OneTimeSetUp]
    public async Task StartAsync()
    {
        if (await IsRunningAsync())
        {
            return;
        }

        var appium = Environment.GetEnvironmentVariable("APPIUM_EXECUTABLE");

        // Run through an interactive login shell so nvm/homebrew PATH setup is applied.
        var command = string.IsNullOrWhiteSpace(appium) ? "appium" : $"\"{appium}\"";
        _process = Process.Start(new ProcessStartInfo("/bin/zsh", ["-lic", $"exec {command} --port {Url.Port} --log-level warn"])
        {
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false
        }) ?? throw new InvalidOperationException("Could not start appium.");

        _process.OutputDataReceived += (_, e) => { if (e.Data != null) TestContext.Progress.WriteLine($"[appium] {e.Data}"); };
        _process.ErrorDataReceived += (_, e) => { if (e.Data != null) TestContext.Progress.WriteLine($"[appium] {e.Data}"); };
        _process.BeginOutputReadLine();
        _process.BeginErrorReadLine();

        var deadline = DateTime.UtcNow.AddSeconds(60);
        while (DateTime.UtcNow < deadline)
        {
            if (_process.HasExited)
            {
                Assert.Fail("Appium exited during startup. Install it with 'npm i -g appium' and 'appium driver install mac2'.");
            }

            if (await IsRunningAsync())
            {
                return;
            }

            await Task.Delay(500);
        }

        Assert.Fail("Timed out waiting for the Appium server to start.");
    }

    [OneTimeTearDown]
    public void Stop()
    {
        if (_process is { HasExited: false })
        {
            _process.Kill(entireProcessTree: true);
        }

        _process?.Dispose();
    }

    private static async Task<bool> IsRunningAsync()
    {
        try
        {
            using var client = new HttpClient { Timeout = TimeSpan.FromSeconds(2) };
            var response = await client.GetAsync(new Uri(Url, "/status"));
            return response.IsSuccessStatusCode;
        }
        catch (Exception)
        {
            return false;
        }
    }
}
