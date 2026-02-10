using LanguageTutor.Server.Models;
using System.Text;

namespace LanguageTutor.Server.Services.Translators
{
    public interface ITranslator
    {
        void ProcessWord(string word, StringBuilder res);
        void ProcessWordAdvanced(string word, LinkedTextRowProps linkedTextRowProps);
    }
}
