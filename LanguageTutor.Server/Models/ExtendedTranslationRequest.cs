using System.Security.Cryptography.X509Certificates;

namespace LanguageTutor.Server.Models
{
    public class ExtendedTranslationRequest:  TranslationRequest
    {
        public string? Resource { get; set; }
        public bool? SaveXhtml { get; set; }
    }
}
