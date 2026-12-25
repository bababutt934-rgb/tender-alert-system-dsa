// Forms/DeadlinesPanel.cs
// Shows all tenders ordered by nearest closing date using the Min Heap.
// Colour-codes rows: red = ≤7 days, orange = ≤30 days, green = ok.

using System;
using System.Drawing;
using System.Windows.Forms;
using TenderAlertSystem.DataStructures;
using TenderAlertSystem.Models;

namespace TenderAlertSystem.Forms
{
    public class DeadlinesPanel : UserControl
    {
        private MainForm     main;
        private DataGridView grid;

        public DeadlinesPanel(MainForm mainForm)
        {
            main      = mainForm;
            BackColor = ColorPalette.Background;
            Padding   = new Padding(24, 20, 24, 20);
            BuildUI();
            LoadGrid();
        }

        private void BuildUI()
        {
            var heading = UIHelper.MakeHeading("Upcoming Deadlines");
            heading.Location = new Point(0, 0);
            Controls.Add(heading);

            var sub = UIHelper.MakeSubHeading("Tenders ordered by nearest closing date — powered by Min Heap");
            sub.Location = new Point(0, 32);
            Controls.Add(sub);

            // Legend
            var legendFlow = new FlowLayoutPanel { Location = new Point(0, 60), Size = new Size(600, 30), BackColor = ColorPalette.Background };
            void Legend(string text, Color c)
            {
                var lbl = new Label { Text = "■ " + text, ForeColor = c, Font = new Font("Segoe UI", 9f), AutoSize = true, Margin = new Padding(0, 0, 16, 0) };
                legendFlow.Controls.Add(lbl);
            }
            Legend("URGENT  (≤ 7 days)",  ColorPalette.Danger);
            Legend("Closing soon  (≤ 30 days)", ColorPalette.Warning);
            Legend("Open",                 ColorPalette.Success);
            Legend("Expired",              ColorPalette.TextLight);
            Controls.Add(legendFlow);

            var card = UIHelper.MakeCard(0);
            card.Location = new Point(0, 100);
            card.Anchor   = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
            card.Size     = new Size(Width - 48, Height - 130);
            Controls.Add(card);

            grid = UIHelper.MakeGrid();
            grid.Columns.Add("Rank",    "#");
            grid.Columns.Add("ID",      "Tender ID");
            grid.Columns.Add("Title",   "Title");
            grid.Columns.Add("Dept",    "Department");
            grid.Columns.Add("Cat",     "Category");
            grid.Columns.Add("Closing", "Closing Date");
            grid.Columns.Add("Days",    "Days Left");
            grid.Columns.Add("Status",  "Status");

            grid.Columns[0].Width = 40;
            grid.Columns[1].Width = 80;
            grid.Columns[2].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            grid.Columns[3].Width = 160;
            grid.Columns[4].Width = 110;
            grid.Columns[5].Width = 100;
            grid.Columns[6].Width = 80;
            grid.Columns[7].Width = 90;
            grid.Dock = DockStyle.Fill;
            card.Controls.Add(grid);

            Resize += (s, e) => { if (card != null) card.Size = new Size(Width - 48, Height - 130); };

            var btnRefresh = UIHelper.MakeSecondaryButton("↺  Refresh", 100);
            btnRefresh.Location = new Point(0, 65);
            btnRefresh.Click += (s, e) => LoadGrid();
            Controls.Add(btnRefresh);
        }

        private void LoadGrid()
        {
            grid.Rows.Clear();

            // Copy the heap so we don't destroy the original
            MinHeap tempHeap = new MinHeap();
            int     size     = main.TenderMgr.DeadlineHeap.Size;

            // Access heapArray via a copy-extract loop on a duplicate heap
            // We rebuild a temp heap from the linked list (same approach as MinHeap.DisplayByDeadline)
            var current = main.TenderMgr.TenderList.Head;
            while (current != null) { tempHeap.Insert(current.Data); current = current.Next; }

            int rank = 1;
            while (tempHeap.Size > 0)
            {
                Tender? t = tempHeap.ExtractMin();
                if (t == null) break;

                int    days    = (t.ClosingDate.Date - DateTime.Today).Days;
                string status  = days < 0  ? "Expired"  :
                                 days <= 7  ? "URGENT"   :
                                 days <= 30 ? "Closing"  : "Open";
                Color  rowClr  = days < 0  ? ColorPalette.TextLight :
                                 days <= 7  ? ColorPalette.Danger    :
                                 days <= 30 ? ColorPalette.Warning   : ColorPalette.Success;

                int row = grid.Rows.Add(rank, t.TenderID, t.Title, t.Department, t.Category,
                                        t.ClosingDate.ToString("dd MMM yyyy"),
                                        days < 0 ? "—" : days + " days",
                                        status);

                grid.Rows[row].DefaultCellStyle.ForeColor = rowClr;
                if (days >= 0 && days <= 7)
                    grid.Rows[row].DefaultCellStyle.Font = new Font("Segoe UI", 9f, FontStyle.Bold);

                rank++;
            }
        }
    }
}
