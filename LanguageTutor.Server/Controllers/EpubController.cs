using LanguageTutor.Server.Models;
using LanguageTutor.Server.Services;
using LanguageTutor.Server.Services.Translators;
using Microsoft.AspNetCore.Mvc;
using System.IO;
using static System.Net.Mime.MediaTypeNames;

namespace LanguageTutor.Server.Controllers
{

    [ApiController]
    [Route("api/epub")]
    public class EpubController(TranslationService translationService) : ControllerBase
    {
        private readonly TranslationService _translationService = translationService;

        [HttpPost]
        public ComprehensiveResponse Post(ExtendedTranslationRequest translationRequest)
        {
            ControllerUtils.AddCommonHeaders(Request, Response);
            ComprehensiveResponse response = _translationService.GetComprehensiveResponseForWords(translationRequest);
            string path = TranslationService.epub + translationRequest.Resource;
            int p = path.LastIndexOf("/");
            if (p<0)
            {
                throw new Exception("wrong resource " + path);
            }
            string dir = path.Substring(0, p);
            Directory.CreateDirectory(dir);
            int p1 = dir.LastIndexOf("/");
            if (p1 < 0)
            {
                throw new Exception("wrong resource " + path);
            }
            string shortName = dir.Substring(p1 + 1);
            string subName = path.Substring(p + 1);
            string title = shortName + " " + subName;
            List<string> xhtml = _translationService.GenerateXhtml(response, translationRequest,title);
            string epubPath = path + ".epub";
            if (translationRequest.SaveXhtml==true) 
            {
                SaveAll(xhtml, path);
            }
            EpubGenerator.GenerateEpub(xhtml, epubPath, title, "Bible");
            return response;
        }

        private void SaveAll(List<string> xhtml, string path)
        {
            int n = xhtml.Count;
            for(int i=0;i<n;i++)
            {
                System.IO.File.WriteAllText(path + "_"+(i+1) + ".html", xhtml[i]);
            }
        }
 
        [HttpOptions]
        public IActionResult Options()
        {
            ControllerUtils.AddCommonOptionHeaders(Request, Response);
            return Ok();
        }
    }
}
