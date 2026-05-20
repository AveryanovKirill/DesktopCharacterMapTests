namespace DesktopCharacterMapTests.Tests;

[TestFixture]
[Apartment(ApartmentState.STA)]
public class CharacterMapTests : TestBase
{
    [Test]
    public void CopyCopyrightCharacterToClipboard()
    {
        string copiedText = app.CharacterMap.CopyCharacterToClipboard(Settings.CopyrightCharacter);

        Assert.That(app.CharacterMap.IsOpened(), Is.True);
        Assert.That(copiedText, Is.EqualTo(Settings.CopyrightCharacter));
    }
}
