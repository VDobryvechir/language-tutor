using LanguageTutor.Server.Models;
using LanguageTutor.Server.Services;
using LanguageTutor.Server.Services.Translators;
using Microsoft.AspNetCore.Mvc;

namespace LanguageTutor.Server.Controllers
{

    [ApiController]
    [Route("api/word")]
    public class WordController(TranslationService translationService) : ControllerBase
    {
        private readonly TranslationService _translationService = translationService;

        [HttpPost]
        public ComprehensiveResponse Post(TranslationRequest translationRequest)
        {
            ControllerUtils.AddCommonHeaders(Request, Response);
            return _translationService.GetComprehensiveResponseForWords(translationRequest);
        }

 
        [HttpOptions]
        public IActionResult Options()
        {
            ControllerUtils.AddCommonOptionHeaders(Request, Response);

            return Ok();
        }
    }
}
