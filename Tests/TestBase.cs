namespace DesktopCharacterMapTests.Tests;

public class TestBase
{
    protected ApplicationManager app => ApplicationManager.GetInstance();

    [SetUp]
    public void SetupTest()
    {
        _ = app;
    }

    [TearDown]
    public void TearDownTest()
    {
        ApplicationManager.Stop();
    }
}
