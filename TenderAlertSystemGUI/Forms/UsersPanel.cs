// Forms/UsersPanel.cs
// User management: register, subscribe, unsubscribe, view.

using System;
using System.Drawing;
using System.Windows.Forms;
using TenderAlertSystem.Models;

namespace TenderAlertSystem.Forms
{
    public class UsersPanel : UserControl
    {
        private MainForm     main;
        private DataGridView userGrid;
        private ListBox      subscriptionList;
        private Label        selectedUserLabel;

        private static readonly string[] Categories =
            { "IT", "Construction", "Medical Equipment", "Office Supplies", "Transportation", "Electrical Equipment" };

        public UsersPanel(MainForm mainForm)
        {
            main      = mainForm;
            BackColor = ColorPalette.Background;
            Padding   = new Padding(24, 20, 24, 20);
            BuildUI();
            LoadUserGrid();
        }

        private void BuildUI()
        {
            var heading = UIHelper.MakeHeading("User Management");
            heading.Location = new Point(0, 0);
            Controls.Add(heading);

            var sub = UIHelper.MakeSubHeading("Register users and manage category subscriptions");
            sub.Location = new Point(0, 32);
            Controls.Add(sub);

            // ---- Register User card (top) ----
            var regCard = UIHelper.MakeCard(16);
            regCard.Location = new Point(0, 65);
            regCard.Size     = new Size(700, 90);
            Controls.Add(regCard);

            var lblReg = UIHelper.MakeLabel("Register New User", true);
            lblReg.Location = new Point(0, 4);
            regCard.Controls.Add(lblReg);

            var tbID    = UIHelper.MakeTextBox(120); tbID.Location    = new Point(0, 30);  tbID.PlaceholderText    = "User ID";
            var tbName  = UIHelper.MakeTextBox(170); tbName.Location  = new Point(130, 30); tbName.PlaceholderText = "Full Name";
            var tbEmail = UIHelper.MakeTextBox(220); tbEmail.Location = new Point(310, 30); tbEmail.PlaceholderText= "Email";
            var btnReg  = UIHelper.MakePrimaryButton("Register", 100); btnReg.Location = new Point(540, 28);

            regCard.Controls.AddRange(new Control[] { tbID, tbName, tbEmail, btnReg });

            btnReg.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(tbID.Text) || string.IsNullOrWhiteSpace(tbName.Text))
                { MessageBox.Show("ID and Name are required.", "Error"); return; }
                try
                {
                    var u = new User(tbID.Text.Trim(), tbName.Text.Trim(), tbEmail.Text.Trim());
                    if (main.UserMgr.RegisterUser(u))
                    {
                        main.SaveData(); LoadUserGrid();
                        tbID.Text = tbName.Text = tbEmail.Text = "";
                        main.SetStatus($"User '{u.Name}' registered.");
                    }
                    else MessageBox.Show("User ID already exists.", "Duplicate");
                }
                catch (ArgumentException ex) { MessageBox.Show(ex.Message, "Error"); }
            };

            // ---- Split: left = user list, right = subscriptions ----
            var leftCard = UIHelper.MakeCard(0);
            leftCard.Location = new Point(0, 170);
            leftCard.Size     = new Size(430, 340);
            Controls.Add(leftCard);

            userGrid = UIHelper.MakeGrid();
            userGrid.Columns.Add("ID",    "User ID");
            userGrid.Columns.Add("Name",  "Name");
            userGrid.Columns.Add("Email", "Email");
            userGrid.Columns[0].Width = 80;
            userGrid.Columns[1].Width = 130;
            userGrid.Columns[2].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            userGrid.Dock = DockStyle.Fill;
            userGrid.SelectionChanged += UserGridSelectionChanged;
            leftCard.Controls.Add(userGrid);

            // ---- Right: subscription management ----
            var rightCard = UIHelper.MakeCard(14);
            rightCard.Location = new Point(445, 170);
            rightCard.Size     = new Size(360, 340);
            Controls.Add(rightCard);

            selectedUserLabel = new Label
            {
                Text      = "Select a user ←",
                Font      = new Font("Segoe UI", 9f, FontStyle.Bold),
                ForeColor = ColorPalette.TextMid,
                Location  = new Point(0, 0),
                AutoSize  = true
            };
            rightCard.Controls.Add(selectedUserLabel);

            var lblSubs = UIHelper.MakeLabel("Current Subscriptions:", true);
            lblSubs.Location = new Point(0, 24);
            rightCard.Controls.Add(lblSubs);

            subscriptionList = new ListBox
            {
                Location    = new Point(0, 46),
                Size        = new Size(330, 110),
                BorderStyle = BorderStyle.FixedSingle,
                Font        = new Font("Segoe UI", 9.5f),
                BackColor   = Color.White
            };
            rightCard.Controls.Add(subscriptionList);

            // Add subscription
            var cbCat   = UIHelper.MakeComboBox(190); cbCat.Location = new Point(0, 170);
            foreach (string c in Categories) cbCat.Items.Add(c);
            cbCat.SelectedIndex = 0;
            var btnSub = UIHelper.MakePrimaryButton("Subscribe", 115); btnSub.Location = new Point(200, 168);
            rightCard.Controls.Add(cbCat);
            rightCard.Controls.Add(btnSub);

            var btnUnsub = UIHelper.MakeDangerButton("Unsubscribe selected", 200); btnUnsub.Location = new Point(0, 215);
            rightCard.Controls.Add(btnUnsub);

            btnSub.Click += (s, e) =>
            {
                if (userGrid.SelectedRows.Count == 0) return;
                string uid = userGrid.SelectedRows[0].Cells["ID"].Value?.ToString() ?? "";
                string cat = cbCat.SelectedItem?.ToString() ?? "";
                main.UserMgr.Subscribe(uid, cat);
                main.SaveData();
                RefreshSubscriptions(uid);
                main.SetStatus($"Subscribed '{uid}' to '{cat}'.");
            };

            btnUnsub.Click += (s, e) =>
            {
                if (userGrid.SelectedRows.Count == 0 || subscriptionList.SelectedItem == null) return;
                string uid = userGrid.SelectedRows[0].Cells["ID"].Value?.ToString() ?? "";
                string cat = subscriptionList.SelectedItem.ToString() ?? "";
                main.UserMgr.Unsubscribe(uid, cat);
                main.SaveData();
                RefreshSubscriptions(uid);
            };
        }

        private void LoadUserGrid()
        {
            userGrid.Rows.Clear();
            foreach (var u in main.UserMgr.GetAllUsers())
                userGrid.Rows.Add(u.UserID, u.Name, u.Email);
        }

        private void UserGridSelectionChanged(object? sender, EventArgs e)
        {
            if (userGrid.SelectedRows.Count == 0) return;
            string uid = userGrid.SelectedRows[0].Cells["ID"].Value?.ToString() ?? "";
            var u = main.UserMgr.GetUser(uid);
            if (u == null) return;
            selectedUserLabel.Text = $"User: {u.Name}";
            RefreshSubscriptions(uid);
        }

        private void RefreshSubscriptions(string userID)
        {
            var u = main.UserMgr.GetUser(userID);
            subscriptionList.Items.Clear();
            if (u == null) return;
            var subs = u.Subscriptions.Head;
            while (subs != null) { subscriptionList.Items.Add(subs.Data); subs = subs.Next; }
        }
    }
}
