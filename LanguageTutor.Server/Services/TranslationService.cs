using Amazon.Runtime.Internal;
using LanguageTutor.Server.Controllers;
using LanguageTutor.Server.Models;
using LanguageTutor.Server.Services.Translators;
using System;
using System.Security.Cryptography;
using System.Text;
using static System.Net.Mime.MediaTypeNames;
using static System.Net.WebRequestMethods;

namespace LanguageTutor.Server.Services
{
    public class TranslationService
    {
        public static string? dictionaryFile, wordBookPath, simpleDictionaryFile, epub;

        public TranslationService(IConfiguration configuration) {
            simpleDictionaryFile = configuration["Translation:SimpleDictionaryFile"]!;
            dictionaryFile = configuration["Translation:DictionaryFile"]!;
            epub = configuration["Translation:Epub"]!;
            wordBookPath = configuration["Translation:WordBookPath"]!;
            DictionaryFixer.SetDictionaryPath(wordBookPath);
        }

        // Arabic comma, semicolon, question mark and full stop: they separate words like their ASCII counterparts
        private static bool IsArabicPunctuation(char c) => c is '\u060C' or '\u061B' or '\u061F' or '\u06D4';

        public List<string> TranslateToLanguage(string sourceLanguage, string destLanguage, List<string> text, out Dictionary<string,string> wordBook) 
        {
            ITranslator translator = TranslatorFactory.GetTranslatorInstance(sourceLanguage, destLanguage, dictionaryFile, wordBookPath);
            wordBook = [];
            List<string> result = [];
            StringBuilder res = new("", 4000);
            StringBuilder word = new("", 128);
            foreach (string s in text) {
                if (s == null)
                {
                    continue;
                }
                int n = s.Length;
                for (int i = 0; i < n; i++)
                {
                    char c = s[i];
                    if (c >= 'a' && c <= 'z' || c >= 'A' && c <= 'Z' || c == '-' && word.Length>0 || c>=128 && !IsArabicPunctuation(c))
                    {
                        word.Append(c);
                    }
                    else
                    {
                        if (word.Length > 0)
                        {
                            ProcessWordTranslation(word.ToString(), res, translator, wordBook);
                            word.Clear();
                        }
                        res.Append(c);
                    }
                }
                if (word.Length > 0)
                {
                    ProcessWordTranslation(word.ToString(), res, translator, wordBook);
                    word.Clear();
                }
                result.Add(res.ToString());
                res.Clear();
            }
            return result;
        }

        public List<List<WordToken>> ConvertLinesToTokens(List<string> text)
        {
            List<List<WordToken>> result = [];
            StringBuilder word = new("", 128);
            StringBuilder res = new("", 128);
            foreach (string s in text)
            {
                if (s == null)
                {
                    continue;
                }
                List<WordToken> tokens = [];
                int n = s.Length;
                for (int i = 0; i < n; i++)
                {
                    char c = s[i];
                    if (c >= 'a' && c <= 'z' || c >= 'A' && c <= 'Z' || c == '-' && word.Length > 0 || 
                        (c >= 128 && c!= '«' && c!= '»' && !IsArabicPunctuation(c)))
                    {
                        if (res.Length > 0)
                        {
                            WordToken token = new() { Token = res.ToString(), Kind = WordKind.IsNonWord };
                            tokens.Add(token);
                            res.Clear();
                        }
                        word.Append(c);
                    }
                    else
                    {
                        if (word.Length > 0)
                        {
                            WordToken token = new () { Token = word.ToString(), Kind = WordKind.IsWord }; 
                            tokens.Add(token);
                            word.Clear();
                        }
                        res.Append(c);
                    }
                }
                if (word.Length > 0)
                {
                    WordToken token = new() { Token = word.ToString(), Kind = WordKind.IsWord };
                    tokens.Add(token);
                    word.Clear();
                }
                if (res.Length > 0)
                {
                    WordToken token = new() { Token = res.ToString(), Kind = WordKind.IsNonWord };
                    tokens.Add(token);
                    res.Clear();
                }
                result.Add(tokens);
            }
            return result;
        }

        public Dictionary<string,string> GetWordTranslations(List<string> data, string origLang)
        {
            Dictionary<string, string> res = [];
            Dictionary<string, DictionaryEntry> source = DictionaryReader.ReadCachedDictionary(dictionaryFile, origLang);
            List<List<WordToken>> tokens = ConvertLinesToTokens(data);
            int n = tokens.Count;
            for(int i=0;i<n;i++)
            {
                List<WordToken> words = tokens[i];
                int m = words.Count;
                for(int j=0;j<m;j++)
                {
                    WordToken wt = words[j];
                    if (wt.Kind!=WordKind.IsWord)
                    {
                        continue;
                    }
                    string w = wt.Token.ToLower();
                    if (source.ContainsKey(w))
                    {
                        DictionaryEntry de = source[w];
                        if (de.Tr==null || de.Tr.Count==0 || !de.Tr.ContainsKey("en"))
                        {
                            continue;
                        }
                        string v = de.Tr["en"];
                        res[w] = v;
                    }
                }
            }
            return res;
        }

        public Dictionary<string, DictionaryEntry> CollectWordsForOriginalLanguage(List<List<WordToken>> tokens, string origLang)
        {
            Dictionary<string, DictionaryEntry> words = [];
            Dictionary<string, DictionaryEntry> source = DictionaryReader.ReadCachedDictionary(dictionaryFile, origLang);
            foreach (var line in tokens)
            {
                foreach (var word in line)
                {
                    if (word.Kind == WordKind.IsWord)
                    {
                        string key = word.Token!.ToLower();
                        if (source.TryGetValue(key, out var item))
                        {
                            words[key] = item;
                        }
                    }
                }
            }
            return words;
        }

        public List<string> TranslateFromComprehensive(Dictionary<string, DictionaryEntry> words, string origLang, string lang, List<List<WordToken>> tokens)
        {
            ITranslator translator = TranslatorFactory.GetComprehensiveInstance(origLang, lang, wordBookPath, words);
            StringBuilder buf = new ();
            List<string> result = [];
            foreach (var line in tokens) 
            {
                foreach (var word in line)
                {
                    if (word.Kind != WordKind.IsWord)
                    {
                        buf.Append(word.Token!);
                    }
                    else
                    {
                        translator.ProcessWord(word.Token!, buf);
                    }
                }
                result.Add(buf.ToString());
                buf.Clear();
            }
            return result;
        }

        public ComprehensiveResponse GetComprehensiveResponseForWords(TranslationRequest translationRequest)
        {
            List<TranslationResponse> lines = [];
            List<AdvancedTranslationResponse> advancedLines = [];
            ComprehensiveResponse response = new() { Lines = lines, AdvancedLines = advancedLines };
            if (translationRequest == null || translationRequest.OriginalLanguage == null || translationRequest.OriginalLanguage.Length == 0 || translationRequest.Languages == null || translationRequest.Languages.Length == 0)
            {
                return response;
            }
            List<string> text = translationRequest.Text ?? ([]);
            string origLang = translationRequest.OriginalLanguage;
            List<List<WordToken>> tokens = ConvertLinesToTokens(text);
            Dictionary<string, DictionaryEntry> words = CollectWordsForOriginalLanguage(tokens, origLang);
            response.Words = words;
            LinesAndLang[]? foreign = translationRequest.Foreign;
            for (int i = 0; i < translationRequest.Languages.Length; i++)
            {
                string lang = translationRequest.Languages[i];
                List<string> block = TranslateFromComprehensive(words, origLang, lang, tokens);
                TranslationResponse item = new() { Text = block, Language = lang };
                lines.Add(item);
                LinkedTextProps advancedBlock = TranslateFromComprehensiveAdvanced(words, origLang, lang, tokens);
                AdvancedTranslationResponse advancedItem = new() { Text = advancedBlock, Language = lang };
                advancedLines.Add(advancedItem);
                if (foreign != null)
                {
                    List<string>? linesExtra = findTextForLanguage(foreign, lang);
                    if (linesExtra != null)
                    {
                        List<List<WordToken>> tokensExtra = ConvertLinesToTokens(linesExtra);
                        SimpleDictionary simpleDictionary = SimpleDictionaryFactory.GetSimpleDictionary(lang);
                        simpleDictionary.processTokens(tokensExtra, block);
                        simpleDictionary.processTokensAdvanced(tokensExtra, advancedBlock);
                    }
                }
            }
            return response;
        }

        private List<string>? findTextForLanguage(LinesAndLang[] foreign, string lang)
        {
            int n = foreign.Length;
            for (int i = 0; i < n; i++)
            {
                if (foreign[i].Language == lang)
                {
                    return foreign[i].Text;
                }
            }
            return null;
        }

        public LinkedTextProps TranslateFromComprehensiveAdvanced(Dictionary<string, DictionaryEntry> words, string origLang, string lang, List<List<WordToken>> tokens)
        {
            ITranslator translator = TranslatorFactory.GetComprehensiveInstance(origLang, lang, wordBookPath, words);
            List<LinkedTextRowProps> rows = [];
            foreach (var line in tokens)
            {
                LinkedTextRowProps linkedTextRowProps = new () { Stil = [], Blocks = [] };
                foreach (var word in line)
                {
                    if (word.Kind != WordKind.IsWord)
                    {
                        linkedTextRowProps.AddPlainText(word.Token!);
                    }
                    else
                    {
                        translator.ProcessWordAdvanced(word.Token!, linkedTextRowProps);
                    }
                }
                rows.Add(linkedTextRowProps);
            }
            return new LinkedTextProps() { Rows = rows };
        }

        public List<string> GenerateXhtml(ComprehensiveResponse r, ExtendedTranslationRequest data, string title)
        {
            List<string> res = [];
            Dictionary<string, List<string>> foreign = MakeForeignMap(data.Foreign ?? []);
            List<string> verses = data.Text ?? [];
            int n = verses.Count;
            int m = r.AdvancedLines==null? 0 : r.AdvancedLines.Count;
            for(int i=0;i<n;i++)
            {
                StringBuilder s = new StringBuilder();
                GenerateXhtmlHeader(s, "V"+(i+1));
                if (i==0)
                {
                    s.Append("<h1 style='color:blue'>");
                    s.Append(title);
                    s.Append("</h1>");
                }
                s.Append("<h2 style='color:blue' id='orig'>");
                s.Append(i + 1);
                s.Append(".");
                s.Append(verses[i]);
                s.Append("</h2>");
                GenerateLinks(s, m, r.AdvancedLines);
                for(int j=0;j<m;j++)
                {
                    AdvancedTranslationResponse tr = r.AdvancedLines![j];
                    string lang = tr.Language ?? "uu";
                    LinkedTextRowProps? txt = i < tr.Text!.Rows.Count ? tr.Text.Rows[i] : null;
                    List<string>? origPool = foreign.ContainsKey(lang) ? foreign[lang] : null;
                    if (origPool==null)
                    {
                        continue;
                    }
                    string orig = i < origPool.Count ? origPool[i] : "";
                    s.Append("<section id=\"");
                    s.Append(lang);
                    s.Append("\">");
                    s.Append("<h2 style='color:green'><a href='#orig'>");
                    s.Append(i + 1);
                    s.Append(".[");
                    s.Append(lang);
                    s.Append("] </a>");
                    s.Append(orig);
                    s.Append("</h2>");
                    if (txt!=null)
                    {
                        AddSimpleStaff(s, txt);
                    }
                    s.Append("</section>");
                }
                GenerateXhtmlFooter(s);
                res.Add(s.ToString());
            }
            return res;
        }

        private void GenerateLinks(StringBuilder s, int m, List<AdvancedTranslationResponse>? lines)
        {
            s.AppendLine("<div>");
            for (int i = 0; i < m; i++)
            {
                string lang = lines![i].Language;
                if (lang != null)
                {
                    s.Append(" <a href=\"#");
                    s.Append(lang);
                    s.Append("\"> ");
                    s.Append(lang);
                    s.Append("</a> ");
                }
            }
            s.AppendLine("</div>");
        }
        private void AddSimpleStaff(StringBuilder s, LinkedTextRowProps t)
        {
            int n = t.Blocks.Count;
            for(int i=0;i<n;i++)
            {
                AddSimpleRow(s, t.Blocks[i]);
                s.Append(" ");
            }
        }

        public static readonly Dictionary<string, string> StilColors = new Dictionary<string, string>
        {
            { "pairTrans", "brown" },
            { "pairForeign", "blue" },
            { "pairForeignTrans", "green" }
        };
        private void AddSimpleRow(StringBuilder s, LinkedTextBlock t)
        {
            int n = t.Kids==null ? 0 : t.Kids.Count;
            if (t.Stil != null && t.Stil.Count > 0 && StilColors.ContainsKey(t.Stil[0]))
            {
                s.Append("<span style='color:");
                s.Append(StilColors[t.Stil[0]]);
                s.Append("'>");
                s.Append(t.Txt);
                s.Append(' ');
                s.Append("</span>");
            } else
            {
                s.Append(t.Txt);
                s.Append(' ');
            }
            for (int i = 0; i < n; i++)
            {
                AddSimpleRow(s, t.Kids![i]);
            }
        }

        private Dictionary<string, List<string>> MakeForeignMap(LinesAndLang[] list)
        {
            Dictionary<string, List<string>> res = [];
            int n = list.Length;
            for(int i=0;i<n;i++)
            {
                LinesAndLang l = list[i];
                res[l.Language] = l.Text;
            }
            return res;
        }
        private void GenerateXhtmlHeader(StringBuilder s, string title)
        {
            s.Append("<html xmlns=\"http://www.w3.org/1999/xhtml\"><head><title>");
            s.Append(title);
            s.AppendLine("</title></head><body>");
        }
        private void GenerateXhtmlFooter(StringBuilder s)
        {
            s.AppendLine("</body></html>");
        }

        private static void ProcessWordTranslation(string word, StringBuilder res, ITranslator translator, Dictionary<string, string> wordBook)
        {
            translator.ProcessWord(word, res);            
        }
    }
}
