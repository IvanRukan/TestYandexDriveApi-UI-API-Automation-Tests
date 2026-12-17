using Aquality.Selenium.Browsers;
using TestYandexApi.Framework.Utils;

namespace TestYandexApi.Framework.Tests
{
    public abstract class BaseTest
    {
        [SetUp]
        public void SetUp()
        {
            AqualityServices.Logger.Info($"Starting test: {TestContext.CurrentContext.Test.Name}");
            var browser = AqualityServices.Browser;
            browser.Maximize();
            browser.GoTo(Configuration.ProjectConfig.BaseUrl);
        }

        [TearDown]
        public void TearDown()
        {
            AqualityServices.Logger.Info("Starting test teardown");

            if (AqualityServices.IsBrowserStarted)
            {
                AqualityServices.Browser.Quit();
            }

            AqualityServices.Logger.Info("Test teardown completed");
            AqualityServices.Logger.Info($"Finished test: {TestContext.CurrentContext.Test.Name}");
        }
    }
}
