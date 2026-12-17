using Aquality.Selenium.Browsers;
using System.Security.Cryptography;

namespace TestYandexApi.YandexDriveTests.Utils
{
    public static class HashHelper
    {
        public static string ComputeSha256(byte[] data)
        {
            using var sha256 = SHA256.Create();
            var hashBytes = sha256.ComputeHash(data);
            var hash = Convert.ToHexString(hashBytes).ToLowerInvariant();
            AqualityServices.Logger.Info($"Computed SHA256 hash: {hash}");
            return hash;
        }
    }
}
