using System.Collections.Generic;
using System.Linq;
using FilterAndSort.Models;

namespace FilterAndSort.DataAccess
{
    public class VerseDAO
    {
        private List<VerseDataModel> _verses;

        public VerseDAO()
        {
            // Initialize with sample data
            _verses = new List<VerseDataModel>
            {
                new VerseDataModel { Book = "Genesis", Chapter = 1, Verse = 1, Text = "In the beginning...", Importance = 5 },
                new VerseDataModel { Book = "Exodus", Chapter = 20, Verse = 13, Text = "You shall not murder.", Importance = 8 },
                new VerseDataModel { Book = "Psalms", Chapter = 23, Verse = 1, Text = "The Lord is my shepherd...", Importance = 3 },
                new VerseDataModel { Book = "John", Chapter = 3, Verse = 16, Text = "For God so loved the world...", Importance = 10 },
                new VerseDataModel { Book = "Romans", Chapter = 8, Verse = 28, Text = "And we know that in all things...", Importance = 7 },
                // Add more sample data as needed
            };
        }

        public List<VerseDataModel> GetAllVerses()
        {
            return _verses;
        }

        public List<VerseDataModel> GetLeastImportantVerses(int numToFind)
        {
            var result = (from verse in _verses
                          orderby verse.Importance
                          select verse).Take(numToFind).ToList();
            return result;
        }

        public List<VerseDataModel> GetMostImportantVerses(int numToFind)
        {
            var result = _verses.OrderByDescending(verse => verse.Importance)
                                .Take(numToFind)
                                .ToList();
            return result;
        }
    }
}