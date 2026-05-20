using FlaUI.Core.AutomationElements;
using FlaUI.Core.Definitions;

namespace DesktopCharacterMapTests.Helpers;

public class HelperBase
{
    protected readonly ApplicationManager manager;

    protected HelperBase(ApplicationManager manager)
    {
        this.manager = manager;
    }

    protected Window MainWindow => manager.MainWindow;

    protected AutomationElement WaitElement(
        Func<AutomationElement?> findElement,
        int timeoutSeconds = 10)
    {
        DateTime end = DateTime.Now.AddSeconds(timeoutSeconds);

        while (DateTime.Now < end)
        {
            AutomationElement? element = findElement();
            if (element is not null && !element.Properties.IsOffscreen.ValueOrDefault)
            {
                return element;
            }

            Thread.Sleep(200);
        }

        throw new TimeoutException("Desktop element was not found in time.");
    }

    protected AutomationElement? FindButtonByName(params string[] names)
    {
        AutomationElement[] buttons = MainWindow.FindAllDescendants(cf => cf.ByControlType(ControlType.Button));

        return buttons.FirstOrDefault(button =>
            names.Any(name => string.Equals(button.Name, name, StringComparison.CurrentCultureIgnoreCase)));
    }
}
