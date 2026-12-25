// Forms/SearchPanel.cs
// Provides all search operations, each powered by its data structure.
// Tab control separates the five search modes.

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using TenderAlertSystem.Models;

namespace TenderAlertSystem.Forms
{
    public class SearchPanel : UserControl
    {
        private MainForm main;
        private DataGridView resultGrid;
        private Label        resultCount;

        public SearchPanel(MainForm mainForm)
        {
            main      = mainForm;
            BackColor = ColorPalette.Background;
            Padding   = new Padding(24, 20, 24, 20);
            BuildUI();
        }

        private void BuildUI()
        {
            var heading = UIHelper.MakeHeading("Search Tenders");
            heading.Location = new Point(0, 0);
            Controls.Add(heading);

            var sub = UIHelper.MakeSubHeading("Search using different data structures");
            sub.Location = new Point(0, 32);
            Controls.Add(sub);

            // ---- Tabs ----
            var tabs = new TabControl
            {
                Location = new Point(0, 65),
                Size     = new Size(960, 130),
                Font     = new Font("Segoe UI", 9f)
            };

            tabs.TabPages.Add(BuildIDTab());
            tabs.TabPages.Add(BuildPrefixTab());
            tabs.TabPages.Add(BuildDateTab());
            tabs.TabPages.Add(BuildCategoryTab());
            tabs.TabPages.Add(BuildLocationTab());

            Controls.Add(tabs);

            // ---- Results ----
            resultCount = new Label
            {
                Location  = new Point(0, 208),
                AutoSize  = true,
                Font      = new Font("Segoe UI", 9f, FontStyle.Bold),
                ForeColor = ColorPalette.TextMid
            };
            Controls.Add(resultCount);

            var card = UIHelper.MakeCard(0);
            card.Location = new Point(0, 232);
            card.Anchor   = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
            card.Size     = new Size(Width - 48, Height - 265);
            Controls.Add(card);

            resultGrid = UIHelper.MakeGrid();
            resultGrid.Columns.Add("ID",      "Tender ID");
            resultGrid.Columns.Add("Title",   "Title");
            resultGrid.Columns.Add("Dept",    "Department");
            resultGrid.Columns.Add("Cat",     "Category");
            resultGrid.Columns.Add("Loc",     "Location");
            resultGrid.Columns.Add("Budget",  "Budget");
            resultGrid.Columns.Add("Closing", "Closing");
            resultGrid.Columns[0].Width = 80;
            resultGrid.Columns[1].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            resultGrid.Columns[2].Width = 150;
            resultGrid.Columns[3].Width = 110;
            resultGrid.Columns[4].Width = 90;
            resultGrid.Columns[5].Width = 100;
            resultGrid.Columns[6].Width = 90;
            resultGrid.Dock = DockStyle.Fill;
            card.Controls.Add(resultGrid);

            Resize += (s, e) => { if (tabs != null) tabs.Width = Width - 48; if (card != null) card.Size = new Size(Width - 48, Height - 265); };
        }

        // ---- Tab: Search by Tender ID (Hash Table) ----
        private TabPage BuildIDTab()
        {
            var page = new TabPage("  🔑  By ID  (Hash Table)") { BackColor = ColorPalette.CardBg };
            var tb = UIHelper.MakeTextBox(220); tb.Location = new Point(16, 20); tb.PlaceholderText = "e.g. TND001";
            var btn = UIHelper.MakePrimaryButton("Search", 100); btn.Location = new Point(248, 18);
            var info = new Label { Text = "Uses Hash Table → O(1) average lookup", Location = new Point(16, 56), AutoSize = true, Font = new Font("Segoe UI", 8f), ForeColor = ColorPalette.TextLight };
            btn.Click += (s, e) =>
            {
                var t = main.TenderMgr.HashTable.Search(tb.Text.Trim().ToUpper());
                ShowResults(t == null ? new List<Tender>() : new List<Tender> { t });
            };
            page.Controls.AddRange(new Control[] { tb, btn, info });
            return page;
        }

        // ---- Tab: Search by Title Prefix (Trie) ----
        private TabPage BuildPrefixTab()
        {
            var page = new TabPage("  🌳  By Prefix  (Trie)") { BackColor = ColorPalette.CardBg };
            var tb = UIHelper.MakeTextBox(220); tb.Location = new Point(16, 20); tb.PlaceholderText = "e.g. Comp";
            var btn = UIHelper.MakePrimaryButton("Search", 100); btn.Location = new Point(248, 18);
            var info = new Label { Text = "Uses Trie → O(prefix length + results)", Location = new Point(16, 56), AutoSize = true, Font = new Font("Segoe UI", 8f), ForeColor = ColorPalette.TextLight };
            btn.Click += (s, e) =>
            {
                var ids = main.TenderMgr.TitleTrie.PrefixSearch(tb.Text.Trim());
                var results = new List<Tender>();
                foreach (var id in ids) { var t = main.TenderMgr.HashTable.Search(id); if (t != null) results.Add(t); }
                ShowResults(results);
            };
            page.Controls.AddRange(new Control[] { tb, btn, info });
            return page;
        }

        // ---- Tab: Search by Closing Date (AVL Tree) ----
        private TabPage BuildDateTab()
        {
            var page = new TabPage("  🌲  By Date  (AVL Tree)") { BackColor = ColorPalette.CardBg };
            var dtp = UIHelper.MakeDatePicker(180); dtp.Location = new Point(16, 20);
            var btn = UIHelper.MakePrimaryButton("Search", 100); btn.Location = new Point(206, 18);
            var info = new Label { Text = "Uses AVL Tree → O(log n)", Location = new Point(16, 56), AutoSize = true, Font = new Font("Segoe UI", 8f), ForeColor = ColorPalette.TextLight };
            btn.Click += (s, e) =>
            {
                var results = main.TenderMgr.DateTree.SearchByDate(dtp.Value.Date);
                ShowResults(results);
            };
            page.Controls.AddRange(new Control[] { dtp, btn, info });
            return page;
        }

        // ---- Tab: Search by Category ----
        private TabPage BuildCategoryTab()
        {
            var page = new TabPage("  📂  By Category") { BackColor = ColorPalette.CardBg };
            var cb = UIHelper.MakeComboBox(220); cb.Location = new Point(16, 20);
            var seen = new System.Collections.Generic.HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var cur = main.TenderMgr.TenderList.Head;
            while (cur != null) { if (seen.Add(cur.Data.Category)) cb.Items.Add(cur.Data.Category); cur = cur.Next; }
            if (cb.Items.Count > 0) cb.SelectedIndex = 0;
            var btn = UIHelper.MakePrimaryButton("Search", 100); btn.Location = new Point(248, 18);
            btn.Click += (s, e) =>
            {
                string cat = cb.SelectedItem?.ToString() ?? "";
                var results = new List<Tender>();
                var c = main.TenderMgr.TenderList.Head;
                while (c != null) { if (c.Data.Category.Equals(cat, StringComparison.OrdinalIgnoreCase)) results.Add(c.Data); c = c.Next; }
                ShowResults(results);
            };
            page.Controls.AddRange(new Control[] { cb, btn });
            return page;
        }

        // ---- Tab: Search by Location ----
        private TabPage BuildLocationTab()
        {
            var page = new TabPage("  📍  By Location") { BackColor = ColorPalette.CardBg };
            var cb = UIHelper.MakeComboBox(220); cb.Location = new Point(16, 20);
            var seen = new System.Collections.Generic.HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var cur = main.TenderMgr.TenderList.Head;
            while (cur != null) { if (seen.Add(cur.Data.Location)) cb.Items.Add(cur.Data.Location); cur = cur.Next; }
            if (cb.Items.Count > 0) cb.SelectedIndex = 0;
            var btn = UIHelper.MakePrimaryButton("Search", 100); btn.Location = new Point(248, 18);
            btn.Click += (s, e) =>
            {
                string loc = cb.SelectedItem?.ToString() ?? "";
                var results = new List<Tender>();
                var c = main.TenderMgr.TenderList.Head;
                while (c != null) { if (c.Data.Location.Equals(loc, StringComparison.OrdinalIgnoreCase)) results.Add(c.Data); c = c.Next; }
                ShowResults(results);
            };
            page.Controls.AddRange(new Control[] { cb, btn });
            return page;
        }

        // Fill the result grid with a list of tenders
        private void ShowResults(List<Tender> results)
        {
            resultGrid.Rows.Clear();
            foreach (var t in results)
            {
                resultGrid.Rows.Add(
                    t.TenderID, t.Title, t.Department, t.Category,
                    t.Location, t.EstimatedBudget.ToString("N0"),
                    t.ClosingDate.ToString("dd MMM yy")
                );
            }
            resultCount.Text = $"Results: {results.Count} tender(s) found";
            resultCount.ForeColor = results.Count == 0 ? ColorPalette.Danger : ColorPalette.Success;
        }
    }
}
