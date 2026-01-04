using System;
using System.Windows.Forms;
using FilterAndSort.BusinessLogic;
using FilterAndSort.Models;

namespace FilterAndSort.Forms
{
    public partial class FrmVerseList : Form
    {
        // Step 1: Number of verses to show
        private int _numToShow = 10;

        // Step 2: Business logic instance
        private VerseLogic _verseLogic;

        public FrmVerseList()
        {
            InitializeComponent();

            _verseLogic = new VerseLogic();

            // Step 5: Track bar max value
            trbNumberToShow.Minimum = 1;
            trbNumberToShow.Maximum = 50; // or based on data
            trbNumberToShow.Value = _numToShow;

            // Load initial data
            RefreshVersesDgv();

            // Event handlers
            trbNumberToShow.Scroll += trbNumberToShow_Scroll;
            rdoShowLeastImportant.CheckedChanged += RdoShowLeastImportant_CheckedChanged;
            rdoShowMostImportant.CheckedChanged += RdoShowMostImportant_CheckedChanged;
            rdoShowAll.CheckedChanged += RdoShowAll_CheckedChanged;
        }

        // Step 2: Track bar scroll event handler
        private void trbNumberToShow_Scroll(object sender, EventArgs e)
        {
            _numToShow = trbNumberToShow.Value;

            if (rdoShowLeastImportant.Checked)
            {
                RdoShowLeastImportant_CheckedChanged(sender, e);
            }
            else if (rdoShowMostImportant.Checked)
            {
                RdoShowMostImportant_CheckedChanged(sender, e);
            }
            else
            {
                RefreshVersesDgv();
            }
        }

        // Step 6: Least important radio button
        private void RdoShowLeastImportant_CheckedChanged(object sender, EventArgs e)
        {
            if (rdoShowLeastImportant.Checked)
            {
                var list = _verseLogic.GetLeastImportantVerses(_numToShow);
                _versesBindingSource.DataSource = list;
                FormatVersesDgv();
            }
        }

        // Step 6: Most important radio button
        private void RdoShowMostImportant_CheckedChanged(object sender, EventArgs e)
        {
            if (rdoShowMostImportant.Checked)
            {
                var list = _verseLogic.GetMostImportantVerses(_numToShow);
                _versesBindingSource.DataSource = list;
                FormatVersesDgv();
            }
        }

        // Step 6: Show all radio button
        private void RdoShowAll_CheckedChanged(object sender, EventArgs e)
        {
            if (rdoShowAll.Checked)
            {
                RefreshVersesDgv();
            }
        }

        // Refresh data grid with all verses
        private void RefreshVersesDgv()
        {
            var allVerses = _verseLogic.GetAllVerses();
            _versesBindingSource.DataSource = allVerses;
            FormatVersesDgv();
        }

        // Format data grid view (columns etc.)
        private void FormatVersesDgv()
        {
            // Example: dataGridView1.Columns["Reference"].HeaderText = "Verse Reference";
            // Example: dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }
    }
}