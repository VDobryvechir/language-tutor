using LanguageTutor.Server.Models;
using LanguageTutor.Server.Utils;
using Microsoft.Extensions.Configuration;
using System.Data;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace LanguageTutor.Server.Services
{
    public class VerseShifter
    {
        private readonly IConfiguration _configuration;
        private readonly TranslationService _translationService;
        private string? filePattern;
        private string? shiftFilePath;

        public VerseShifter(IConfiguration configuration, TranslationService translationService)
        {
            _configuration = configuration;
            filePattern = configuration["Verses:TextWebRootPath"];
            shiftFilePath = configuration["Verses:ShiftFilePath"];
            _translationService = translationService;
        }

        public void RecordVerseShift(string lang, string book, string chapter, int shift)
        {
            if (shift == 0)
            {
                return;
            }
            string id = lang + book + chapter;
            string fileName = VerseProcessingUtils.FindLocation(filePattern!, id, out string langBlock);
            if (!System.IO.File.Exists(fileName))
            {
                throw new FileNotFoundException(fileName);
            }
            string nextChapter = FindNextChapter(lang, book, chapter);
            string fileNameNext = VerseProcessingUtils.FindLocation(filePattern!, id, out string langBlockNext);
            if (!System.IO.File.Exists(fileNameNext))
            {
                throw new FileNotFoundException(fileNameNext);
            }
            AddShiftRecord(lang, book, chapter, shift, nextChapter);
            string jsonCurrent = System.IO.File.ReadAllText(fileName);
            VerseTextFile? dataCurrent = JsonSerializer.Deserialize<VerseTextFile>(jsonCurrent);
            string jsonNext = System.IO.File.ReadAllText(fileNameNext);
            VerseTextFile? dataNext = JsonSerializer.Deserialize<VerseTextFile>(jsonNext);
            if (dataCurrent == null || dataNext == null)
            {
                throw new Exception("No data or next data for the current chapter");
            }
            MakeVerseMove(dataCurrent, dataNext, lang, chapter, shift);
            var options = new JsonSerializerOptions
            {
                Encoder = JavaScriptEncoder.Create(UnicodeRanges.All),
                WriteIndented = true
            };
            string jsonChangedCurrent = JsonSerializer.Serialize(dataCurrent, options);
            jsonChangedCurrent = VerseProcessingUtils.MakeSafeCleaning(jsonChangedCurrent);
            System.IO.File.WriteAllText(fileName, jsonChangedCurrent);
            string jsonChangedNext = JsonSerializer.Serialize(dataNext, options);
            jsonChangedNext = VerseProcessingUtils.MakeSafeCleaning(jsonChangedNext);
            System.IO.File.WriteAllText(fileNameNext, jsonChangedNext);
        }

        public void MakeVerseMove(VerseTextFile current, VerseTextFile next, string lang,string chapter,int shift)
        {
            
        }

        public string getShiftName(string lang, string book)
        {
            return shiftFilePath + lang + "_" + book + ".json";
        }

        public Dictionary<string, List<ShiftUnit>> ReadShifts(string lang, string book)
        {
            string fileName = getShiftName(lang, book);
            if (!System.IO.File.Exists(fileName))
            {
                return new Dictionary<string, List<ShiftUnit>>();
            }
            string jsonString = System.IO.File.ReadAllText(fileName);
            Dictionary<string, List<ShiftUnit>>? data = JsonSerializer.Deserialize<Dictionary<string, List<ShiftUnit>>>(jsonString);
            return data == null ? new Dictionary<string, List<ShiftUnit>>() : data;
        }

        public string FindNextChapter(string lang, string book, string chapter)
        {
            int chap = int.Parse(chapter) + 1;
            return chap.ToString();
        }
        public void WriteShift(string lang, string book, Dictionary<string, List<ShiftUnit>> data)
        {
            string fileName = getShiftName(lang, book);
            var options = new JsonSerializerOptions
            {
                Encoder = JavaScriptEncoder.Create(UnicodeRanges.All),
                WriteIndented = true
            };
            string jsonChanged = JsonSerializer.Serialize(data, options);
            System.IO.File.WriteAllText(fileName, jsonChanged);
        }

        public void AddShiftRecord(string lang, string book, string chapter, int shift, string nextChapter)
        {
            Dictionary<string, List<ShiftUnit>> data = ReadShifts(lang, book);
            ShiftRecord(data, chapter, shift, nextChapter);
            WriteShift(lang, book, data);
        }

        public void ShiftRecord(Dictionary<string, List<ShiftUnit>> data, string chapter, int shift, string nextChapter)
        {
            if (shift == 0)
            {
                return;
            }
            bool isCurrent = data.TryGetValue(nextChapter, out List<ShiftUnit>? current);
            bool isNext = data.TryGetValue(chapter, out List<ShiftUnit>? next);
            ShiftUnit? top = isCurrent ? current!.Find(item => item.Action == ShiftAction.Top) : null;
            ShiftUnit? bottom = isNext ? next!.Find(item => item.Action == ShiftAction.Bottom) : null;
            if (top != null && bottom != null)
            {
                top.Verse += shift;
                bottom.Verse += shift;
            } else if (top != null || bottom!=null)
            {
                throw new InvalidOperationException("No match between top and bottom");
            } else 
            {
                top = new ShiftUnit() { Chapter = nextChapter, Action = ShiftAction.Top, Verse = shift };
                bottom = new ShiftUnit() { Chapter = chapter, Action = ShiftAction.Bottom, Verse = shift };
                if (isCurrent)
                {
                    current!.Add(top);
                } else
                {
                    data[chapter] = new List<ShiftUnit>() { top };
                }
                if (isNext)
                {
                    next!.Add(bottom);
                } else
                {
                    data[nextChapter] = new List<ShiftUnit>() { bottom };
                }
            }
        }
    }
}
