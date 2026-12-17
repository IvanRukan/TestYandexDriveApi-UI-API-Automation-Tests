namespace TestYandexApi.Framework.Models.GenerationModels
{
    public class GenerationConfig
    {
        public required int BodyMinLength { get; set; }
        public required int BodyMaxLength { get; set; }
        public required int TitleMinLength { get; set; }
        public required int TitleMaxLength { get; set; }
    }
}
