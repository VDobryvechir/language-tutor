using LanguageTutor.Server.Models;
using LanguageTutor.Server.Services;
using LanguageTutor.Server.Utils;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;

namespace LanguageTutor.Server.Controllers
{
    [ApiController]
    [Route("api/fixsmart")]

    public class FixSmartController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly TranslationService _translationService;
        private string? filePattern;
        private string? problemPath;
        private string? smartTemplate;

        public FixSmartController(IConfiguration configuration, TranslationService translationService)
        {
            _configuration = configuration;
            filePattern = configuration["Verses:TextWebRootPath"];
            problemPath = configuration["Verses:ProblemPath"];
            smartTemplate = configuration["Verses:SmartTemplate"];
            _translationService = translationService;
        }

        [HttpGet]
        public ActionResult Get(string lang, string book, string chapter, string hint, string tag, string file) 
        {
            string id = lang+book+chapter;
            string fileName = VerseProcessingUtils.FindLocation(filePattern!, id, out string langBlock);
            if (!System.IO.File.Exists(fileName))
            {
                throw new FileNotFoundException(fileName);
            }
            string jsonString = System.IO.File.ReadAllText(fileName);
            VerseTextFile? data = JsonSerializer.Deserialize<VerseTextFile>(jsonString);
            if (data == null)
            {
                throw new InvalidDataException("file is empty " + fileName);
            }            
            int index = data.TargetLanguages.FindIndex((item) => item == lang);
            if (index < 0)
            {
                throw new InvalidDataException("lang is not contained in this file " + lang);
            }
            if (data.TargetLanguages.Count != data.TargetLines.Count)
            {
                throw new InvalidDataException("Not equal size of TargetLines and TargetLanguages");
            }
            int indexEn = data.TargetLanguages.FindIndex((item) => item == "en");
            if (indexEn < 0)
            {
                throw new InvalidDataException("en is not contained in this file " + lang);
            }
            Dictionary<string, string> info = [];
            info["info"] = "en: " + data.TargetLines[indexEn].Count + " " + lang + ": " + data.TargetLines[index].Count+ "    " + hint;
            info["id"] = id;
            info["tag"] = tag;
            info["file"] = file;
            AddTransInfo(info, "src", data.TargetLines[indexEn]);
            List<string> dst = data.TargetLines[index];
            AddTransInfo(info, "dst", dst);
            Dictionary<string, string> words = _translationService.GetWordTranslations(dst, lang);
            string smartPage = System.IO.File.ReadAllText(smartTemplate);
            smartPage = InsertInfo(smartPage, "$$$info$$$", info);
            smartPage = InsertInfo(smartPage, "$$$word$$$", words);
            return Content(smartPage, "text/html; charset=utf-8");
        }

        private string InsertInfo(string s, string tag, Dictionary<string, string> dict)
        {
            int pos = s.IndexOf("`" + tag + "`");
            if (pos<0)
            {
                return s;
            }
            pos++;
            int posEnd = pos + tag.Length;
            string json = JsonSerializer.Serialize(dict);
            return s.Substring(0, pos) + json + s.Substring(posEnd);
        }

        private void AddTransInfo(Dictionary<string,string> dict, string tag, List<string> data)
        {
            StringBuilder eols = new ();
            StringBuilder line = new();
            int n = data.Count;
            int pre = 0;
            for(int i=0;i<n;i++)
            {
                string d = data[i];
                line.Append(d);
                if (i!=0)
                {
                    eols.Append(',');
                }
                pre += d.Length;
                eols.Append(pre);
            }
            dict[tag] = line.ToString();
            dict[tag + "Eol"] = eols.ToString();
        }

        [HttpPost]
        public ActionResult Post([FromBody] FixSmartBody r) 
        {
            string id = r.Id;
            string eols = r.Eols;
            string tag = r.Tag;
            string file = r.File;
            string fileName = VerseProcessingUtils.FindLocation(filePattern!, id, out string lang);
            if (!System.IO.File.Exists(fileName))
            {
                throw new FileNotFoundException(fileName);
            }
            if (string.IsNullOrEmpty(eols) || string.IsNullOrEmpty(tag) || string.IsNullOrEmpty(file))
            {
                throw new InvalidDataException("eols, tag, file must not be empty");
            }
            List<int> positions = eols.Split(',').Select(int.Parse).ToList();
            int lineNo = positions.Count;
            int shift = r.Shift;
            string jsonString = System.IO.File.ReadAllText(fileName);
            VerseTextFile? data = JsonSerializer.Deserialize<VerseTextFile>(jsonString);
            if (data == null)
            {
                throw new InvalidDataException("file is empty " + fileName);
            }
            if (data.TargetLanguages == null || data.TargetLines == null)
            {
                throw new InvalidDataException("file is present but contains no targetLanguages or targetLines");
            }
            int index = data.TargetLanguages.FindIndex((item) => item == lang);
            if (index < 0)
            {
                throw new InvalidDataException("lang is not contained in this file " + lang);
            }
            int indexEn = data.TargetLanguages.FindIndex((item) => item == "en");
            if (indexEn < 0)
            {
                throw new InvalidDataException("en is not contained in this file " + lang);
            }
            if (data.TargetLanguages.Count != data.TargetLines.Count)
            {
                throw new InvalidDataException("Not equal size of TargetLines and TargetLanguages");
            }
            List<string> trans = data.TargetLines[index];
            if (trans == null || trans.Count == 0)
            {
                throw new InvalidDataException("empty translation ");
            }
            int expectedCount = data.TargetLines[indexEn].Count;
            if (lineNo + shift!=expectedCount)
            {
                throw new InvalidDataException("it is expected to have "+expectedCount+" lines but you provided "+lineNo);
            }
            if (trans.Count == expectedCount)
            {
                throw new InvalidDataException("already fixed");
            }
            string res = VerseProcessingUtils.BreakAtEols(trans, positions);
            if (res.StartsWith("ok"))
            {
                var options = new JsonSerializerOptions
                {
                    Encoder = JavaScriptEncoder.Create(UnicodeRanges.All),
                    WriteIndented = true
                };
                string jsonChanged = JsonSerializer.Serialize(data, options);
                jsonChanged = VerseProcessingUtils.MakeSafeCleaning(jsonChanged);
                System.IO.File.WriteAllText(fileName, jsonChanged);
            }
            if (shift!=0)
            {

            }
            RemoveProblemFromList(tag, problemPath + file);
            return Content(res);
        }

        private void RemoveProblemFromList(string tag, string file)
        {
            if (string.IsNullOrEmpty(tag))
                throw new ArgumentException("Tag cannot be null or empty.", nameof(tag));

            if (!System.IO.File.Exists(file))
                throw new FileNotFoundException("File not found.", file);

            string content = System.IO.File.ReadAllText(file);

            int index = content.IndexOf("<" + tag + ">", StringComparison.Ordinal);
            if (index == -1)
                return; // tag not found, nothing to do
            string lastTag = "</" + tag + ">";
            int indexEnd = content.IndexOf(lastTag, StringComparison.Ordinal);
            if (indexEnd < index)
                return;
            int removeLength = indexEnd + lastTag.Length - index;
            content = content.Remove(index, removeLength);
            System.IO.File.WriteAllText(file, content);
        }

    }
}
