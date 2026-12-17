using Aquality.Selenium.Browsers;
using System.Text;

namespace TestYandexApi.Framework.Utils
{
    public static class RandomDataGenerator
    {
        private static readonly Random random = new();
        private const string Chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";

        public static string RandomString(int minLength, int maxLength)
        {
            var length = random.Next(minLength, maxLength + 1);
            AqualityServices.Logger.Info($"Generating random string of length {length} (from {minLength} to {maxLength})");
            var result = new StringBuilder(length);
            for (var index = 0; index < length; index++)
            {
                result.Append(Chars[random.Next(Chars.Length)]);
            }

            AqualityServices.Logger.Info($"Generated random string: {result}");
            return result.ToString();
        }
    }
}
