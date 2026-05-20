using FlaUI.Core.AutomationElements;
using FlaUI.Core.Definitions;
using FlaUI.Core.Input;
using FlaUI.Core.WindowsAPI;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using FlaUITextBox = FlaUI.Core.AutomationElements.TextBox;

namespace DesktopCharacterMapTests.Helpers;

public class CharacterMapHelper : HelperBase
{
    public CharacterMapHelper(ApplicationManager manager)
        : base(manager)
    {
    }

    public bool IsOpened()
    {
        return MainWindow is not null
            && MainWindow.Properties.ProcessId.ValueOrDefault == manager.Application.ProcessId;
    }

    public string CopyCharacterToClipboard(string character)
    {
        RetryClipboardAction(Clipboard.Clear);
        EnterCharacter(character);
        ClickCopyButton();
        Wait.UntilInputIsProcessed();

        return ReadClipboardText();
    }

    private void EnterCharacter(string character)
    {
        FlaUITextBox copyTextBox = WaitElement(() =>
            MainWindow
                .FindAllDescendants(cf => cf.ByControlType(ControlType.Edit))
                .FirstOrDefault())
            .AsTextBox();

        copyTextBox.Focus();
        Keyboard.TypeSimultaneously(VirtualKeyShort.CONTROL, VirtualKeyShort.KEY_A);
        Keyboard.Type(character);
    }

    private void ClickCopyButton()
    {
        AutomationElement copyButton = WaitElement(() =>
        {
            AutomationElement? localizedButton = FindButtonByName("Copy", "Копировать");
            if (localizedButton is not null)
            {
                return localizedButton;
            }

            return MainWindow
                .FindAllDescendants(cf => cf.ByControlType(ControlType.Button))
                .LastOrDefault();
        });

        copyButton.AsButton().Invoke();
    }

    private static string ReadClipboardText()
    {
        Exception? lastException = null;

        for (int i = 0; i < 10; i++)
        {
            try
            {
                return Clipboard.GetText();
            }
            catch (Exception ex) when (ex is ExternalException or ThreadStateException)
            {
                lastException = ex;
                Thread.Sleep(200);
            }
        }

        throw new InvalidOperationException("Clipboard text could not be read.", lastException);
    }

    private static void RetryClipboardAction(Action action)
    {
        for (int i = 0; i < 10; i++)
        {
            try
            {
                action();
                return;
            }
            catch (ExternalException)
            {
                Thread.Sleep(200);
            }
        }

        action();
    }
}
