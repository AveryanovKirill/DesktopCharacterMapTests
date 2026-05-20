using DesktopCharacterMapTests.Helpers;
using FlaUI.Core.AutomationElements;
using FlaUI.UIA3;
using FlaUIApplication = FlaUI.Core.Application;

namespace DesktopCharacterMapTests;

public sealed class ApplicationManager : IDisposable
{
    private static readonly ThreadLocal<ApplicationManager?> App = new();

    private readonly FlaUIApplication application;
    private readonly UIA3Automation automation;
    private readonly CharacterMapHelper characterMap;

    private ApplicationManager()
    {
        application = FlaUIApplication.Launch(Settings.ApplicationPath);
        automation = new UIA3Automation();
        characterMap = new CharacterMapHelper(this);
    }

    public static ApplicationManager GetInstance()
    {
        if (!App.IsValueCreated || App.Value is null)
        {
            App.Value = new ApplicationManager();
        }

        return App.Value;
    }

    public static void Stop()
    {
        if (App.IsValueCreated)
        {
            App.Value?.Dispose();
            App.Value = null;
        }
    }

    public FlaUIApplication Application => application;

    public UIA3Automation Automation => automation;

    public CharacterMapHelper CharacterMap => characterMap;

    public Window MainWindow => application.GetMainWindow(automation, TimeSpan.FromSeconds(10))
        ?? throw new TimeoutException("Character Map main window was not found.");

    public void Dispose()
    {
        application.Close();
        automation.Dispose();
    }
}
