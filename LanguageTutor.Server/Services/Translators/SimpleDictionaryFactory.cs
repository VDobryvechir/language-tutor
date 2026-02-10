namespace LanguageTutor.Server.Services.Translators
{
    public class SimpleDictionaryFactory
    {
        static Dictionary<string, SimpleDictionary> instanceMap = new ();

        public static SimpleDictionary GetSimpleDictionary(string language)
        {
            if (instanceMap.TryGetValue(language, out SimpleDictionary? simpleDictionary) && simpleDictionary!=null)
            {
                return simpleDictionary;
            }
            if (TranslationService.simpleDictionaryFile==null)
            {
                throw new Exception("No path for simple dictionary");
            }
            SimpleDictionary dictionary = new SimpleDictionary(language, TranslationService.simpleDictionaryFile!);
            instanceMap.Add(language, dictionary);
            return dictionary;

        }
    }
}
