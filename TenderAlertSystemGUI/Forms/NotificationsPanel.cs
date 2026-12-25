// Forms/NotificationsPanel.cs
// Shows all notifications. Left pane = user selector.
// Right pane = that user's notifications in a styled list.

using System;
using System.Drawing;
using System.Windows.Forms;
using TenderAlertSystem.Models;

namespace TenderAlertSystem.Forms
{
    public class NotificationsPanel : UserControl
    {
        private MainForm  main;
        private ListBox   userList;
        private Panel     notiContainer;

        public NotificationsPanel(MainForm mainForm)
        {
            main      = mainForm;
            BackColor = ColorPalette.Background;
            Padding   = new Padding(24, 20, 24, 20);
            BuildUI();
        }

        private void BuildUI()
        {
            var heading = UIHelper.MakeHeading("Notifications");
            heading.Location = new Point(0, 0);
            Controls.Add(heading);

            var sub = UIHelper.MakeSubHeading("Select a user to view their notification history");
            sub.Location = new Point(0, 32);
            Controls.Add(sub);

            // ---- Left: user picker ----
            var leftCard = UIHelper.MakeCard(14);
            leftCard.Location = new Point(0, 70);
            leftCard.Size     = new Size(200, Height - 110);
            leftCard.Anchor   = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Bottom;
            Controls.Add(leftCard);

            var lblUsers = UIHelper.MakeLabel("Users", true);
            lblUsers.Location = new Point(0, 0);
            leftCard.Controls.Add(lblUsers);

            userList = new ListBox
            {
                Location    = new Point(0, 24),
                Size        = new Size(190, 450),
                BorderStyle = BorderStyle.None,
                Font        = new Font("Segoe UI", 10f),
                BackColor   = ColorPalette.CardBg
            };
            foreach (var u in main.UserMgr.GetAllUsers())
                userList.Items.Add($"{u.Name} ({u.UserID})");

            userList.SelectedIndexChanged += (s, e) => LoadNotifications();
            leftCard.Controls.Add(userList);

            // ---- Right: notification cards ----
            notiContainer = new Panel
            {
                Location    = new Point(216, 70),
                Anchor      = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom,
                Size        = new Size(Width - 264, Height - 110),
                BackColor   = ColorPalette.Background,
                AutoScroll  = true
            };
            Controls.Add(notiContainer);

            Resize += (s, e) =>
            {
                if (leftCard     != null) leftCard.Height     = Height - 110;
                if (notiContainer!= null) notiContainer.Size  = new Size(Width - 264, Height - 110);
            };
        }

        private void LoadNotifications()
        {
            notiContainer.Controls.Clear();
            if (userList.SelectedIndex < 0) return;

            // Extract UserID from "Name (ID)" string
            string selected = userList.SelectedItem?.ToString() ?? "";
            int    start    = selected.LastIndexOf('(');
            int    end      = selected.LastIndexOf(')');
            if (start < 0 || end < 0) return;
            string userID = selected.Substring(start + 1, end - start - 1);

            var allNoti  = main.NotificationMgr.GetAllNotifications();
            int y        = 10;
            int shown    = 0;

            for (int i = allNoti.Length - 1; i >= 0; i--)
            {
                var n = allNoti[i];
                if (!n.UserID.Equals(userID, StringComparison.OrdinalIgnoreCase)) continue;

                // Build a notification card
                var card = new Panel
                {
                    Location  = new Point(10, y),
                    Size      = new Size(notiContainer.Width - 30, 110),
                    BackColor = ColorPalette.CardBg,
                    Padding   = new Padding(16, 10, 16, 10)
                };

                // Colour strip on left
                Color strip = n.IsRead ? ColorPalette.TextLight : ColorPalette.Accent;
                card.Paint += (s, ev) =>
                    ev.Graphics.FillRectangle(new SolidBrush(strip), 0, 0, 5, card.Height);

                var titleLbl = new Label
                {
                    Text      = $"[{n.TenderID}]  {n.TenderTitle}",
                    Font      = new Font("Segoe UI", 10f, FontStyle.Bold),
                    ForeColor = ColorPalette.TextDark,
                    Location  = new Point(16, 10),
                    AutoSize  = true
                };
                var catLbl = new Label
                {
                    Text      = $"Category: {n.Category}   |   Closing: {n.ClosingDate:dd MMM yyyy}",
                    Font      = new Font("Segoe UI", 9f),
                    ForeColor = ColorPalette.TextMid,
                    Location  = new Point(16, 36),
                    AutoSize  = true
                };
                var timeLbl = new Label
                {
                    Text      = $"Received: {n.CreatedAt:dd MMM yyyy HH:mm}",
                    Font      = new Font("Segoe UI", 8.5f),
                    ForeColor = ColorPalette.TextLight,
                    Location  = new Point(16, 58),
                    AutoSize  = true
                };
                var statusLbl = new Label
                {
                    Text      = n.IsRead ? "READ" : "UNREAD",
                    Font      = new Font("Segoe UI", 8f, FontStyle.Bold),
                    ForeColor = n.IsRead ? ColorPalette.TextLight : ColorPalette.Accent,
                    Location  = new Point(16, 80),
                    AutoSize  = true
                };

                // Mark as read button
                var btnRead = new Button
                {
                    Text      = "Mark Read",
                    Location  = new Point(card.Width - 110, 70),
                    Size      = new Size(90, 28),
                    FlatStyle = FlatStyle.Flat,
                    BackColor = ColorPalette.AccentLight,
                    ForeColor = ColorPalette.Accent,
                    Font      = new Font("Segoe UI", 8.5f),
                    Cursor    = Cursors.Hand,
                    Visible   = !n.IsRead
                };
                btnRead.FlatAppearance.BorderSize = 0;
                var capturedN = n; // capture for lambda
                btnRead.Click += (s, e) => { capturedN.IsRead = true; main.SaveData(); LoadNotifications(); };

                card.Controls.AddRange(new Control[] { titleLbl, catLbl, timeLbl, statusLbl, btnRead });
                notiContainer.Controls.Add(card);

                y += 118;
                shown++;
            }

            if (shown == 0)
            {
                var empty = new Label
                {
                    Text      = "No notifications for this user.",
                    Location  = new Point(10, 10),
                    AutoSize  = true,
                    ForeColor = ColorPalette.TextMid,
                    Font      = new Font("Segoe UI", 10f)
                };
                notiContainer.Controls.Add(empty);
            }
        }
    }
}
