using Aquality.Selenium.Browsers;
using System.Text.Json;

namespace TestYandexApi.Framework.Utils
{
    public static class JsonLoadHelper
    {
        private static readonly JsonSerializerOptions Options = new()
        {
            PropertyNameCaseInsensitive = true
        };

        public static T LoadJson<T>(string folder, string fileName)
        {
            var filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, folder, fileName);
            AqualityServices.Logger.Info($"Loading json from {filePath}");

            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException($"JSON file not found at {filePath}. Expected file: {fileName} in folder '{folder}'");
            }

            var json = File.ReadAllText(filePath);
            var result = JsonSerializer.Deserialize<T>(json, Options);
            return result ?? throw new InvalidOperationException($"Failed to deserialize JSON from {filePath}");
        }
    }
}
