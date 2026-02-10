using Newtonsoft.Json;
using LanguageTutor.Server.Models;
using System.Text;

namespace LanguageTutor.Server.Services.Translators
{
    public class SimpleDictionary
    {
        Dictionary<string, DictionaryEntry> simpleMap;
        public SimpleDictionary(string lang, string path)
        {
            path = path.Replace("[lang]", lang);
            string json = File.ReadAllText(path);
            Dictionary<string, DictionaryEntry>? result = JsonConvert.DeserializeObject<Dictionary<string, DictionaryEntry>>(json);
            simpleMap = result ?? ([]);
        }

        public void processTokens(List<List<WordToken>> tokens, List<string> text)
        {
            int n = tokens.Count;
            for (int i = 0; i < n; i++)
            {
                List<WordToken> wordTokens = tokens[i];
                string txt = i < text.Count ? text[i] : "";
                StringBuilder sb = new StringBuilder(txt);
                processTokensRow(sb, wordTokens);
                txt = sb.ToString();
                if (i < text.Count)
                {
                    text[i] = txt;
                }
                else
                {
                    text.Add(txt);
                }
            }
        }

        private void processTokensRow(StringBuilder sb, List<WordToken> wordTokens)
        {
            sb.Append("<div class='pair-foreign-row'>");
            int n = wordTokens.Count;
            for (int i=0;i<n;i++)
            {
                WordToken wordToken = wordTokens[i];
                string w = wordToken.Token ?? "";
                if (wordToken.Kind==WordKind.IsNonWord)
                {
                    sb.Append(w);
                } else
                {
                    string word = w.ToLower();
                    if (simpleMap.TryGetValue(word, out DictionaryEntry? entry) && entry!=null && entry.Tr!=null)
                    {
                        sb.Append("<span class='pair-foreign'>");
                        sb.Append(w);
                        sb.Append("</span>");
                        foreach(string key in entry.Tr.Keys)
                        {
                            sb.Append(" <span class='pair-foreign-trans _");
                            sb.Append(key);
                            sb.Append("'>");
                            sb.Append(entry.Tr[key]);
                            sb.Append("</span>");
                        }
                    } else
                    {
                        sb.Append("<span class='pair-unknown'>");
                        sb.Append(w);
                        sb.Append("</span>");
                    }
                    
                }
            }
            sb.Append("</div>");
        }
        
        public void processTokensAdvanced(List<List<WordToken>> tokens, LinkedTextProps text)
        {
            int n = tokens.Count;
            int m = text.Rows.Count;
            for (int i = 0; i < n; i++)
            {
                List<WordToken> wordTokens = tokens[i];

                LinkedTextRowProps txt = i < m ? text.Rows[i] : new LinkedTextRowProps() { Blocks = [], Stil = [] };
                if (i>=m)
                {
                    text.Rows.Add(txt);
                }
                txt.Blocks.Add(processTokensRowAdvanced(wordTokens));
            }
        }

        private LinkedTextBlock processTokensRowAdvanced(List<WordToken> wordTokens)
        {
            List<LinkedTextBlock> kids = [];
            int n = wordTokens.Count;
            for (int i = 0; i < n; i++)
            {
                WordToken wordToken = wordTokens[i];
                string w = wordToken.Token ?? "";
                if (wordToken.Kind == WordKind.IsNonWord)
                {
                    kids.Add(new LinkedTextBlock() { Txt=w});
                }
                else
                {
                    string word = w.ToLower();
                    if (simpleMap.TryGetValue(word, out DictionaryEntry? entry) && entry != null && entry.Tr != null)
                    {
                        kids.Add(new LinkedTextBlock() { Txt = w, Stil = ["pairForeign"] });
                        foreach (string key in entry.Tr.Keys)
                        {
                            kids.Add(new LinkedTextBlock() { Txt = entry.Tr[key], Stil = ["pairForeignTrans", "_"+key] });
                        }
                    }
                    else
                    {
                        kids.Add(new LinkedTextBlock() { Txt = w, Stil = ["pairUnknown"] });
                    }

                }
            }
            return new LinkedTextBlock() {Txt="", Stil=["pairForeignRow"], Kids=kids };
        }


    }
}
