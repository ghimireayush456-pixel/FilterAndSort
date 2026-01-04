using System.Collections.Generic;
using System.Linq;
using FilterAndSort.Models;
using FilterAndSort.DataAccess;

namespace FilterAndSort.BusinessLogic
{
    /// <summary>
    /// Handles core logic for verses, including filtering and conversion.
    /// </summary>
    public class VerseLogic
    {
        private VerseDAO _verseDAO;

        public VerseLogic()
        {
            _verseDAO = new VerseDAO();
        }

        /// <summary>
        /// Gets all verses and converts to display models.
        /// </summary>
        public List<VerseDisplayModel> GetAllVerses()
        {
            var dataVerses = _verseDAO.GetAllVerses();
            return ConvertVerseDataToDisplay(dataVerses);
        }

        /// <summary>
        /// Gets least important verses.
        /// </summary>
        public List<VerseDisplayModel> GetLeastImportantVerses(int numToFind)
        {
            var dataVerses = _verseDAO.GetLeastImportantVerses(numToFind);
            return ConvertVerseDataToDisplay(dataVerses);
        }

        /// <summary>
        /// Gets most important verses.
        /// </summary>
        public List<VerseDisplayModel> GetMostImportantVerses(int numToFind)
        {
            var dataVerses = _verseDAO.GetMostImportantVerses(numToFind);
            return ConvertVerseDataToDisplay(dataVerses);
        }

        /// <summary>
        /// Converts a list of VerseDataModel to VerseDisplayModel for display.
        /// </summary>
        public List<VerseDisplayModel> ConvertVerseDataToDisplay(List<VerseDataModel> dataVerses)
        {
            var displayVerses = new List<VerseDisplayModel>();
            foreach (var verse in dataVerses)
            {
                displayVerses.Add(new VerseDisplayModel
                {
                    Reference = $"{verse.Book} {verse.Chapter}:{verse.Verse}",
                    Text = verse.Text,
                    Importance = verse.Importance
                });
            }
            return displayVerses;
        }
    }
}