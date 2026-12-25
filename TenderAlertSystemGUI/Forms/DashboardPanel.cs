// Forms/DashboardPanel.cs
// Home screen shown on startup.
// Displays summary stat cards, upcoming deadlines, and recent notifications.

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using TenderAlertSystem.Models;

namespace TenderAlertSystem.Forms
{
    public class DashboardPanel : UserControl
    {
        private MainForm main;

        public DashboardPanel(MainForm mainForm)
        {
            main = mainForm;
            BackColor = ColorPalette.Background;
            Padding   = new Padding(24, 20, 24, 20);
            BuildUI();
        }

        private void BuildUI()
        {
            // ---- Page title ----
            var heading = UIHelper.MakeHeading("Dashboard");
            heading.Location = new Point(0, 0);
            Controls.Add(heading);

            var sub = UIHelper.MakeSubHeading("Overview of the Tender Alert System");
            sub.Location = new Point(0, 32);
            Controls.Add(sub);

            // ---- Stat Cards row ----
            int totalTenders       = main.TenderMgr.Count();
            int totalUsers         = main.UserMgr.Count();
            int pendingNoti        = main.NotificationMgr.PendingQueue.Count();
            int closingSoon        = CountClosingSoon();

            var cardsFlow = new FlowLayoutPanel
            {
                Location    = new Point(0, 70),
                Width       = 900,
                Height      = 115,
                BackColor   = ColorPalette.Background,
                WrapContents= false,
                FlowDirection = FlowDirection.LeftToRight
            };

            cardsFlow.Controls.Add(UIHelper.MakeStatCard("Total Tenders",    totalTenders.ToString(),  ColorPalette.Accent,   190));
            cardsFlow.Controls.Add(UIHelper.MakeStatCard("Registered Users",  totalUsers.ToString(),    ColorPalette.Success,  190));
            cardsFlow.Controls.Add(UIHelper.MakeStatCard("Pending Alerts",    pendingNoti.ToString(),   ColorPalette.Warning,  190));
            cardsFlow.Controls.Add(UIHelper.MakeStatCard("Closing ≤ 7 Days",  closingSoon.ToString(),   ColorPalette.Danger,   190));
            Controls.Add(cardsFlow);

            // ---- Two-column lower section ----
            int y = 200;

            // Left: upcoming deadlines table
            var deadlinesCard = UIHelper.MakeCard(14);
            deadlinesCard.Location = new Point(0, y);
            deadlinesCard.Size     = new Size(560, 320);

            var dlHeading = UIHelper.MakeLabel("⏰  Upcoming Deadlines (Top 8)", true);
            dlHeading.Location = new Point(14, 10);
            deadlinesCard.Controls.Add(dlHeading);

            var dlGrid = UIHelper.MakeGrid();
            dlGrid.Location = new Point(0, 36);
            dlGrid.Size     = new Size(560, 270);
            dlGrid.Dock     = DockStyle.None;
            dlGrid.Columns.Add("ID",       "Tender ID");
            dlGrid.Columns.Add("Title",    "Title");
            dlGrid.Columns.Add("Closing",  "Closing");
            dlGrid.Columns.Add("Days",     "Days Left");
            dlGrid.Columns[0].Width = 70;
            dlGrid.Columns[1].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dlGrid.Columns[2].Width = 90;
            dlGrid.Columns[3].Width = 70;

            // Pull sorted tenders from AVL tree
            List<Tender> sorted = main.TenderMgr.DateTree.GetAllInOrder();
            int shown = 0;
            foreach (var t in sorted)
            {
                if (shown >= 8) break;
                int days = (t.ClosingDate.Date - DateTime.Today).Days;
                if (days < 0) continue; // skip expired
                int row = dlGrid.Rows.Add(t.TenderID, t.Title, t.ClosingDate.ToString("dd MMM yyyy"), days + " days");
                if (days <= 7)
                    dlGrid.Rows[row].DefaultCellStyle.ForeColor = ColorPalette.Danger;
                shown++;
            }
            deadlinesCard.Controls.Add(dlGrid);
            Controls.Add(deadlinesCard);

            // Right: recent notifications
            var notiCard = UIHelper.MakeCard(14);
            notiCard.Location = new Point(576, y);
            notiCard.Size     = new Size(380, 320);

            var notiHeading = UIHelper.MakeLabel("🔔  Recent Notifications", true);
            notiHeading.Location = new Point(14, 10);
            notiCard.Controls.Add(notiHeading);

            var notiList = new ListBox
            {
                Location     = new Point(0, 36),
                Size         = new Size(380, 270),
                Dock         = DockStyle.None,
                BorderStyle  = BorderStyle.None,
                Font         = new Font("Segoe UI", 9f),
                BackColor    = ColorPalette.CardBg,
                ForeColor    = ColorPalette.TextDark,
                ItemHeight   = 46
            };

            var allNoti = main.NotificationMgr.GetAllNotifications();
            // Show newest first (reverse)
            int notiShown = 0;
            for (int i = allNoti.Length - 1; i >= 0 && notiShown < 6; i--)
            {
                var n = allNoti[i];
                notiList.Items.Add($"[{n.TenderID}]  {n.TenderTitle}\n  → {n.UserName}  |  {n.ClosingDate:dd MMM yyyy}");
                notiShown++;
            }
            if (notiList.Items.Count == 0)
                notiList.Items.Add("No notifications yet.");

            notiCard.Controls.Add(notiList);
            Controls.Add(notiCard);
        }

        // Count tenders closing within 7 days
        private int CountClosingSoon()
        {
            int count   = 0;
            var current = main.TenderMgr.TenderList.Head;
            while (current != null)
            {
                int days = (current.Data.ClosingDate.Date - DateTime.Today).Days;
                if (days >= 0 && days <= 7) count++;
                current = current.Next;
            }
            return count;
        }
    }
}
