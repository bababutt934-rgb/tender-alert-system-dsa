// Forms/TendersPanel.cs
// Displays all tenders in a styled grid.
// Double-click a row to view full details.
// Toolbar buttons: Refresh, Edit, Delete.

using System;
using System.Drawing;
using System.Windows.Forms;
using TenderAlertSystem.Models;

namespace TenderAlertSystem.Forms
{
    public class TendersPanel : UserControl
    {
        private MainForm       main;
        private DataGridView   grid;
        private Label          countLabel;

        public TendersPanel(MainForm mainForm)
        {
            main      = mainForm;
            BackColor = ColorPalette.Background;
            Padding   = new Padding(24, 20, 24, 20);
            BuildUI();
            LoadGrid();
        }

        private void BuildUI()
        {
            var heading = UIHelper.MakeHeading("All Tenders");
            heading.Location = new Point(0, 0);
            Controls.Add(heading);

            var sub = UIHelper.MakeSubHeading("Full list of government tenders");
            sub.Location = new Point(0, 32);
            Controls.Add(sub);

            // ---- Toolbar ----
            var toolbar = new FlowLayoutPanel
            {
                Location      = new Point(0, 60),
                Size          = new Size(900, 46),
                BackColor     = ColorPalette.Background,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents  = false
            };

            var btnAdd = UIHelper.MakePrimaryButton("➕  Add New", 120);
            btnAdd.Click += (s, e) =>
            {
                main.ShowPanel(new AddTenderPanel(main));
                main.SetActiveButton((Button)main.Controls.Find("btnAddTender", true)[0]);
            };

            var btnEdit   = UIHelper.MakeSecondaryButton("✏  Edit",   100);
            var btnDelete = UIHelper.MakeDangerButton("🗑  Delete", 100);
            var btnRefresh= UIHelper.MakeSecondaryButton("↺  Refresh", 100);

            countLabel = new Label
            {
                AutoSize  = true,
                ForeColor = ColorPalette.TextMid,
                Font      = new Font("Segoe UI", 9f),
                Padding   = new Padding(8, 10, 0, 0)
            };

            toolbar.Controls.AddRange(new Control[] { btnAdd, btnEdit, btnDelete, btnRefresh, countLabel });
            Controls.Add(toolbar);

            // ---- Grid ----
            var card = UIHelper.MakeCard(0);
            card.Location = new Point(0, 112);
            card.Anchor   = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
            card.Size     = new Size(Width - 48, Height - 150);
            Controls.Add(card);

            grid = UIHelper.MakeGrid();
            grid.Columns.Add("ID",       "Tender ID");
            grid.Columns.Add("Title",    "Title");
            grid.Columns.Add("Dept",     "Department");
            grid.Columns.Add("Cat",      "Category");
            grid.Columns.Add("Loc",      "Location");
            grid.Columns.Add("Budget",   "Budget (PKR)");
            grid.Columns.Add("Pub",      "Published");
            grid.Columns.Add("Close",    "Closing Date");

            grid.Columns[0].Width = 80;
            grid.Columns[1].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            grid.Columns[2].Width = 150;
            grid.Columns[3].Width = 110;
            grid.Columns[4].Width = 90;
            grid.Columns[5].Width = 110;
            grid.Columns[6].Width = 85;
            grid.Columns[7].Width = 90;

            grid.Dock   = DockStyle.Fill;
            grid.DoubleClick += GridDoubleClick;
            card.Controls.Add(grid);

            // ---- Edit button ----
            btnEdit.Click += (s, e) =>
            {
                if (grid.SelectedRows.Count == 0) { MessageBox.Show("Select a tender first.", "Info"); return; }
                string id = grid.SelectedRows[0].Cells["ID"].Value?.ToString() ?? "";
                var tender = main.TenderMgr.GetTenderByID(id);
                if (tender != null) ShowEditDialog(tender);
            };

            // ---- Delete button ----
            btnDelete.Click += (s, e) =>
            {
                if (grid.SelectedRows.Count == 0) { MessageBox.Show("Select a tender first.", "Info"); return; }
                string id = grid.SelectedRows[0].Cells["ID"].Value?.ToString() ?? "";
                if (MessageBox.Show($"Delete tender '{id}'?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    main.TenderMgr.DeleteTender(id);
                    main.SaveData();
                    LoadGrid();
                    main.SetStatus($"Tender {id} deleted.");
                }
            };

            // ---- Refresh button ----
            btnRefresh.Click += (s, e) => LoadGrid();

            Resize += (s, e) =>
            {
                if (card != null) card.Size = new Size(Width - 48, Height - 150);
            };
        }

        public void LoadGrid()
        {
            grid.Rows.Clear();
            var current = main.TenderMgr.TenderList.Head;
            int count   = 0;
            while (current != null)
            {
                var t = current.Data;
                int days = (t.ClosingDate.Date - DateTime.Today).Days;
                int row  = grid.Rows.Add(
                    t.TenderID,
                    t.Title,
                    t.Department,
                    t.Category,
                    t.Location,
                    t.EstimatedBudget.ToString("N0"),
                    t.PublicationDate.ToString("dd MMM yy"),
                    t.ClosingDate.ToString("dd MMM yy")
                );
                // Colour-code closing date
                if (days < 0)
                    grid.Rows[row].Cells["Close"].Style.ForeColor = ColorPalette.TextLight;
                else if (days <= 7)
                    grid.Rows[row].Cells["Close"].Style.ForeColor = ColorPalette.Danger;
                else if (days <= 30)
                    grid.Rows[row].Cells["Close"].Style.ForeColor = ColorPalette.Warning;

                count++;
                current = current.Next;
            }
            countLabel.Text = $"{count} tender(s)";
        }

        private void GridDoubleClick(object? sender, EventArgs e)
        {
            if (grid.SelectedRows.Count == 0) return;
            string id     = grid.SelectedRows[0].Cells["ID"].Value?.ToString() ?? "";
            var tender    = main.TenderMgr.GetTenderByID(id);
            if (tender != null) ShowDetailDialog(tender);
        }

        private void ShowDetailDialog(Tender t)
        {
            var dlg = new Form
            {
                Text            = $"Tender Details — {t.TenderID}",
                Size            = new Size(500, 400),
                StartPosition   = FormStartPosition.CenterParent,
                BackColor       = ColorPalette.Background,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox     = false
            };
            var card = UIHelper.MakeCard(20);
            card.Dock = DockStyle.Fill;

            void AddRow(string label, string val, int y)
            {
                var lbl = new Label { Text = label + ":", Font = new Font("Segoe UI", 9f, FontStyle.Bold), ForeColor = ColorPalette.TextMid, Location = new Point(20, y), AutoSize = true };
                var val2 = new Label { Text = val, Font = new Font("Segoe UI", 9.5f), ForeColor = ColorPalette.TextDark, Location = new Point(160, y), AutoSize = true };
                card.Controls.Add(lbl); card.Controls.Add(val2);
            }
            int y = 16;
            AddRow("Tender ID",   t.TenderID,                            y); y += 26;
            AddRow("Title",       t.Title,                                y); y += 26;
            AddRow("Department",  t.Department,                           y); y += 26;
            AddRow("Category",    t.Category,                             y); y += 26;
            AddRow("Location",    t.Location,                             y); y += 26;
            AddRow("Budget (PKR)",t.EstimatedBudget.ToString("N0"),       y); y += 26;
            AddRow("Published",   t.PublicationDate.ToString("dd MMM yyyy"), y); y += 26;
            AddRow("Closing",     t.ClosingDate.ToString("dd MMM yyyy"),  y); y += 36;

            var descLbl = new Label { Text = "Description:", Font = new Font("Segoe UI", 9f, FontStyle.Bold), ForeColor = ColorPalette.TextMid, Location = new Point(20, y), AutoSize = true };
            var descVal = new Label { Text = t.Description, Font = new Font("Segoe UI", 9.5f), ForeColor = ColorPalette.TextDark, Location = new Point(20, y + 20), MaximumSize = new Size(430, 60), AutoSize = true };
            card.Controls.Add(descLbl); card.Controls.Add(descVal);

            dlg.Controls.Add(card);
            dlg.ShowDialog(this);
        }

        private void ShowEditDialog(Tender t)
        {
            main.ShowPanel(new AddTenderPanel(main, t));
        }
    }
}
