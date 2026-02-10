namespace LanguageTutor.Server.Models
{
    public class ShiftUnit
    {
        public int Verse { get; set; }
        public ShiftAction Action { get; set; }
        public long AudioStart { get; set; }
        public long AudioStop { get; set; }
        public string Chapter { get; set; }

    }

    public enum ShiftAction
    {
        Top,
        Bottom
    }
}
