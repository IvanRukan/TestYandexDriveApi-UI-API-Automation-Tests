using DotNetEnv;
using TestYandexApi.YandexDriveTests.Models.EnvModels;

namespace TestYandexApi.YandexDriveTests.Utils
{
    public static class EnvProvider
    {
        static EnvProvider()
        {
            Env.Load();
        }

        public static UserProfile User => new UserProfile
        {
            Username = Env.GetString("YANDEX_USERNAME"),
            Password = Env.GetString("YANDEX_PASSWORD")
        };

        public static string YandexToken => Env.GetString("YANDEX_TOKEN");
    }
}
