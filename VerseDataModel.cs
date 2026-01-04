namespace FilterAndSort.Models
{
    /// <summary>
    /// Represents raw verse data.
    /// </summary>
    public class VerseDataModel
    {
        public string Book { get; set; }
        public int Chapter { get; set; }
        public int Verse { get; set; }
        public string Text { get; set; }
        public int Importance { get; set; }
    }
}