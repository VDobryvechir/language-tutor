namespace LanguageTutor.Server.Models
{
    public class TranslationResponse
    {
        public List<string>? Text { get; set; }

        public string? Language { get; set; }
        public Dictionary<string, string>? WordBook { get; set; }
    }

    public class AdvancedTranslationResponse
    {
        public required LinkedTextProps Text { get; set; }

        public required string Language { get; set; }
        public Dictionary<string, string>? WordBook { get; set; }
    }

}
