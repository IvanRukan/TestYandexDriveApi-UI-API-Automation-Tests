using Aquality.Selenium.Browsers;
using TestYandexApi.Framework.Utils;
using TestYandexApi.YandexDriveTests.Models.ConfModels;

namespace TestYandexApi.YandexDriveTests.Utils
{
    public static class TestDataProvider
    {
        private const string ProjectConfigFilename = "testData.json";
        private const string ResourcesFolder = "Resources";
        private static readonly Lazy<TestData> TestDataLazy = new(JsonLoadHelper.LoadJson<TestData>(ResourcesFolder, ProjectConfigFilename));

        public static TestData TestData
        {
            get
            {
                var data = TestDataLazy.Value;
                AqualityServices.Logger.Info($"Loaded test data from resources. Test image path: {data.TestImagePath}");
                return data;
            }
        }

        public static string TestImagePath
        {
            get
            {
                var imagePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, ResourcesFolder, TestData.TestImagePath);
                AqualityServices.Logger.Info($"Resolved test image full path: {imagePath}");
                return imagePath;
            }
        }
    }
}
