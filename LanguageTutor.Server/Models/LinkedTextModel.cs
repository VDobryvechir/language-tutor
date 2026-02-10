using System.Reflection;

namespace LanguageTutor.Server.Models
{
    public class LinkedTextBlock
    {
        public string? Ext {  get; set; }
        public string? Title { get; set; }
        public required string Txt {  get; set; }
        public List<string>? Stil {  get; set; }
        public List<LinkedTextBlock>? Kids { get; set; }
    }

    public class LinkedTextRowProps
    {
        public required List<LinkedTextBlock> Blocks { get; set; }
        public required List<string> Stil { get; set; }

        public void AddPlainText(string text)
        {
            Blocks.Add(new LinkedTextBlock() { Txt = text });
        }
    }

    public class LinkedTextProps
    {
        public required List<LinkedTextRowProps> Rows { get; set; }
    }

}
