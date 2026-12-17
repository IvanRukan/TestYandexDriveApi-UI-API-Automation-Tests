using TestYandexApi.Framework.Models.GenerationModels;

namespace TestYandexApi.YandexDriveTests.Models.ConfModels
{
    public class ProjectConfig
    {
        public required string BaseUrl { get; set; }
        public required GenerationConfig Generation { get; set; }
        public required string BaseUrlApi { get; set; }
        public required string UploadFolder { get; set; }
    }
}
