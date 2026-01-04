namespace FilterAndSort.Models
{
    /// <summary>
    /// Represents verse data formatted for display.
    /// </summary>
    public class VerseDisplayModel
    {
        public string Reference { get; set; }
        public string Text { get; set; }
        public int Importance { get; set; }
    }
}