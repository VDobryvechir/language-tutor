using LanguageTutor.Server.Models;
using LanguageTutor.Server.Utils;
using System.Text;
using System.Web;

namespace LanguageTutor.Server.Services.Translators
{
    public class WordBook(string language, string ordUrl, string wordBookPath, Dictionary<string, MonoEntry> monoDictionary) : ITranslator
    {
        protected readonly string _language = language;
        protected readonly string _ordUrl = ordUrl, _wordBookPath = wordBookPath;
        protected readonly Dictionary<string, MonoEntry> _monoDictionary = monoDictionary;


        public virtual void PreProcessWord(string word, StringBuilder res, string tagInfo)
        {
            res.Append("<span ");
            res.Append(tagInfo);
            res.Append('>');
        }

        public virtual string? PreProcessWordAdvanced(string word)
        {
            return null;
        }

        public virtual void ProcessWord(string word, StringBuilder res)
        {
            string lowerCase = word.ToLower();
            StringBuilder sb = new();
            StringBuilder insider = new();
            if (_monoDictionary.TryGetValue(lowerCase, out var monoEntry) && monoEntry!=null)
            {
                sb.Append(" class='pair-link ");
                sb.Append(monoEntry.Gender);
                sb.Append("' title='");
                string declination = monoEntry.Declination == null? "" : TextUtil.CleanJsonString(String.Join(",", monoEntry.Declination.Values.ToList()));
                string description = TextUtil.CleanJsonString(monoEntry.Description ?? "");
                string deep = TextUtil.CleanJsonString(monoEntry.DeepDescription ?? "");
                sb.Append(declination);
                sb.Append(" ! ");
                sb.Append(description);
                if (deep!=null && deep.Length!=0)
                {
                    sb.Append(" !! ");
                    sb.Append(deep);
                }
                sb.Append("' ");
                insider.Append(" <span class='pair-total'><span class='pair-declination'>");
                if (monoEntry.Declination != null)
                {
                    foreach (KeyValuePair<string, string> keyPair in monoEntry.Declination)
                    {
                        insider.Append(" <span class='pair-decline ");
                        insider.Append(keyPair.Key);
                        insider.Append("' title='");
                        insider.Append(keyPair.Key);
                        insider.Append("'>");
                        insider.Append(TextUtil.CleanJsonString(keyPair.Value));
                        insider.Append("</span>");
                    }
                }
                insider.Append("</span> <span class='pair-gender'>");
                insider.Append(monoEntry.Gender);
                insider.Append("</span> <span class='pair-description'>");
                insider.Append(description);
                insider.Append("</span> <span class='pair-deep'>");
                insider.Append(deep);
                insider.Append("</span> <span class='pair-expression'>");
                ProcessExpression(insider, monoEntry.Expression);
                insider.Append("</span></span>");
            } else
            {
                sb.Append(" class='pair-link' ");
            }
            PreProcessWord(word, res, sb.ToString());
            res.Append(word);
            PostProcessWord(word, res);
            res.Append(insider);
        }

        public virtual void ProcessWordAdvanced(string word, LinkedTextRowProps linkedTextRowProps)
        {
            string lowerCase = word.ToLower();
            StringBuilder sb = new();
            LinkedTextBlock linkedTextBlock = new() { Txt=word, Stil = [] };
            linkedTextRowProps.Blocks.Add(linkedTextBlock);

            if (_monoDictionary.TryGetValue(lowerCase, out var monoEntry) && monoEntry!=null)
            {
                linkedTextBlock.Stil.Add("pairLink");
                if (monoEntry.Gender!=null)
                {
                    linkedTextBlock.Stil.Add(monoEntry.Gender);
                }

                string declination = monoEntry.Declination==null ? "": TextUtil.CleanJsonString(String.Join(",", monoEntry.Declination.Values.ToList()));
                string description = TextUtil.CleanJsonString(monoEntry.Description ?? "");
                string deep = TextUtil.CleanJsonString(monoEntry.DeepDescription ?? "");
                sb.Append(declination);
                sb.Append(" ! ");
                sb.Append(description);
                if (deep != null && deep.Length != 0)
                {
                    sb.Append(" !! ");
                    sb.Append(deep);
                }
                LinkedTextBlock pairDeclination = new() { Txt = "", Stil = ["pairDeclination"], Kids = [] };
                LinkedTextBlock insider = new() { Txt = "", Stil = ["pairTotal"], Kids = [pairDeclination] };
                linkedTextRowProps.Blocks.Add(insider);
                if (monoEntry.Declination!=null)
                {
                    foreach (KeyValuePair<string, string> keyPair in monoEntry.Declination)
                    {
                        pairDeclination.Kids.Add(new LinkedTextBlock()
                        {
                            Txt = TextUtil.CleanJsonString(keyPair.Value),
                            Title = keyPair.Key,
                            Stil = ["pairDecline", keyPair.Key]
                        });
                    }
                }
                insider.Kids.Add(new LinkedTextBlock() { Txt= monoEntry.Gender ?? "", Stil = ["pairGender"] });
                insider.Kids.Add(new LinkedTextBlock() { Txt = description, Stil = ["pairDescription"] });
                insider.Kids.Add(new LinkedTextBlock() { Txt = deep ?? "", Stil = ["pairDeep"] });
                LinkedTextBlock pairExpression = new() { Txt = "", Stil = ["pairExpression"], Kids = [] };
                insider.Kids.Add(pairExpression);
                ProcessExpressionAdvanced(pairExpression.Kids, monoEntry.Expression);
            }
            else
            {
                linkedTextBlock.Stil.Add("pairLink");
            }
            string? ext = PreProcessWordAdvanced(word);
            if (ext != null)
            {
                linkedTextBlock.Ext = ext;
            }
            linkedTextBlock.Title = sb.ToString();
        }

        private static void ProcessExpression(StringBuilder sb, Dictionary<string,MonoEntry>? expr)
        {
            if (expr == null) 
                return;
            foreach(KeyValuePair<string,MonoEntry> kvp in expr)
            { 
                sb.Append(" <span class='pair-expr-entry'><span class='pair-expr-key'>");
                sb.Append(kvp.Key);
                if (kvp.Value != null && kvp.Value.Description != null)
                {
                    sb.Append(" </span><span class='pair-expr-description'>");
                    sb.Append(TextUtil.CleanJsonString(kvp.Value.Description));
                }
                if (kvp.Value != null && kvp.Value.DeepDescription != null)
                {
                    sb.Append(" </span><span class='pair-expr-deep'>");
                    sb.Append(TextUtil.CleanJsonString(kvp.Value.DeepDescription));
                }
                sb.Append(" </span></span>");
            }
        }

        private static void ProcessExpressionAdvanced(List<LinkedTextBlock> top, Dictionary<string, MonoEntry>? expr)
        {
            if (expr == null)
                return;
            foreach (KeyValuePair<string, MonoEntry> kvp in expr)
            {
                LinkedTextBlock item = new () { Txt="", Stil = ["pairExprEntry"], Kids = [] };
                top.Add(item);
                item.Kids.Add(new LinkedTextBlock() { Txt = kvp.Key, Stil = ["pairExprKey"] });
                if (kvp.Value != null && kvp.Value.Description != null)
                {
                    item.Kids.Add(new LinkedTextBlock() { Txt = TextUtil.CleanJsonString(kvp.Value.Description), Stil = ["pairExprDescription"] });
                }
                if (kvp.Value != null && kvp.Value.DeepDescription != null)
                {
                    item.Kids.Add(new LinkedTextBlock() { Txt = TextUtil.CleanJsonString(kvp.Value.DeepDescription), Stil = ["pairExprDeep"] });
                }
            }
        }

        public virtual void PostProcessWord(string word, StringBuilder res)
        {
            res.Append("</span>");
        }

    }
}
