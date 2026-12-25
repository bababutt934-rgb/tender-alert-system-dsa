// Forms/MainForm.cs
// The main application window.
// Contains a sidebar navigation panel and a content panel (right side).
// Clicking a sidebar button swaps the content panel to the matching view.

using System;
using System.Drawing;
using System.Windows.Forms;
using TenderAlertSystem.Services;

namespace TenderAlertSystem.Forms
{
    public class MainForm : Form
    {
        // ---- Shared service instances (passed to child forms) ----
        public TenderManager       TenderMgr       { get; private set; }
        public UserManager         UserMgr         { get; private set; }
        public NotificationManager NotificationMgr { get; private set; }
        public AlertManager        AlertMgr        { get; private set; }
        public SearchManager       SearchMgr       { get; private set; }

        // ---- Layout panels ----
        private Panel   sidebarPanel;
        private Panel   contentPanel;
        private Label   titleLabel;
        private Label   statusLabel;

        // ---- Sidebar buttons ----
        private Button btnDashboard;
        private Button btnTenders;
        private Button btnAddTender;
        private Button btnSearch;
        private Button btnDeadlines;
        private Button btnUsers;
        private Button btnNotifications;

        // Currently active sidebar button (for highlight)
        private Button? activeButton;

        public MainForm()
        {
            InitializeServices();
            BuildUI();
            LoadData();
            ShowPanel(new DashboardPanel(this));
            SetActiveButton(btnDashboard);
        }

        // ---- Initialize all backend services ----
        private void InitializeServices()
        {
            DataStore.EnsureDataFolder();
            TenderMgr       = new TenderManager();
            UserMgr         = new UserManager();
            NotificationMgr = new NotificationManager();
            AlertMgr        = new AlertManager(UserMgr, NotificationMgr);
            SearchMgr       = new SearchManager(TenderMgr);
        }

        // ---- Load saved data or seed sample data ----
        private void LoadData()
        {
            var savedTenders       = DataStore.LoadTenders();
            var savedUsers         = DataStore.LoadUsers();
            var savedNotifications = DataStore.LoadNotifications();

            if (savedTenders.Length == 0 && savedUsers.Length == 0)
            {
                SeedSampleData();
            }
            else
            {
                TenderMgr.LoadFromList(savedTenders);
                UserMgr.LoadFromArray(savedUsers);
                NotificationMgr.LoadFromArray(savedNotifications);
            }
        }

        private void SeedSampleData()
        {
            var sampleTenders = SampleData.GetSampleTenders();
            foreach (var t in sampleTenders) TenderMgr.AddTender(t);
            var (sampleUsers, subscriptions) = SampleData.GetSampleUsers();
            for (int i = 0; i < sampleUsers.Length; i++)
            {
                UserMgr.RegisterUser(sampleUsers[i]);
                foreach (string cat in subscriptions[i])
                    UserMgr.Subscribe(sampleUsers[i].UserID, cat);
            }
            SaveData();
        }

        // ---- Save all data to JSON ----
        public void SaveData()
        {
            DataStore.SaveTenders(TenderMgr.GetAllTenders());
            DataStore.SaveUsers(UserMgr.GetAllUsers());
            DataStore.SaveNotifications(NotificationMgr.GetAllNotifications());
        }

        // ---- Swap the content panel ----
        public void ShowPanel(UserControl panel)
        {
            contentPanel.Controls.Clear();
            panel.Dock = DockStyle.Fill;
            contentPanel.Controls.Add(panel);
        }

        // ---- Highlight the active sidebar button ----
        public void SetActiveButton(Button btn)
        {
            if (activeButton != null)
            {
                activeButton.BackColor = ColorPalette.SidebarBg;
                activeButton.ForeColor = ColorPalette.SidebarText;
            }
            activeButton = btn;
            activeButton.BackColor = ColorPalette.Accent;
            activeButton.ForeColor = Color.White;
        }

        // ---- Update the bottom status bar ----
        public void SetStatus(string message)
        {
            statusLabel.Text = "  " + message;
        }

        // ---- Build the entire UI layout ----
        private void BuildUI()
        {
            // Window settings
            Text            = "Tender Alert System";
            Size            = new Size(1200, 720);
            MinimumSize     = new Size(1000, 600);
            StartPosition   = FormStartPosition.CenterScreen;
            BackColor       = ColorPalette.Background;
            Font            = new Font("Segoe UI", 9f);
            FormBorderStyle = FormBorderStyle.Sizable;

            // ---- Top header bar ----
            Panel headerPanel = new Panel
            {
                Dock      = DockStyle.Top,
                Height    = 55,
                BackColor = ColorPalette.HeaderBg,
                Padding   = new Padding(10, 0, 10, 0)
            };

            titleLabel = new Label
            {
                Text      = "🏛  TENDER ALERT SYSTEM",
                ForeColor = Color.White,
                Font      = new Font("Segoe UI", 15f, FontStyle.Bold),
                AutoSize  = true,
                Location  = new Point(15, 12)
            };

            Label subtitleLabel = new Label
            {
                Text      = "Government Procurement Management",
                ForeColor = Color.FromArgb(180, 220, 255),
                Font      = new Font("Segoe UI", 8f),
                AutoSize  = true,
                Location  = new Point(18, 36)
            };

            headerPanel.Controls.Add(titleLabel);
            headerPanel.Controls.Add(subtitleLabel);

            // ---- Bottom status bar ----
            Panel statusPanel = new Panel
            {
                Dock      = DockStyle.Bottom,
                Height    = 28,
                BackColor = ColorPalette.SidebarBg
            };
            statusLabel = new Label
            {
                Dock      = DockStyle.Fill,
                Text      = "  Ready",
                ForeColor = Color.FromArgb(180, 220, 255),
                Font      = new Font("Segoe UI", 8f),
                TextAlign = ContentAlignment.MiddleLeft
            };
            statusPanel.Controls.Add(statusLabel);

            // ---- Sidebar ----
            sidebarPanel = new Panel
            {
                Dock      = DockStyle.Left,
                Width     = 210,
                BackColor = ColorPalette.SidebarBg,
                Padding   = new Padding(0, 10, 0, 0)
            };

            // ---- Content area ----
            contentPanel = new Panel
            {
                Dock      = DockStyle.Fill,
                BackColor = ColorPalette.Background,
                Padding   = new Padding(0)
            };

            // Build sidebar buttons
            int btnY = 10;
            btnDashboard      = MakeSidebarButton("  📊  Dashboard",       ref btnY);
            btnTenders        = MakeSidebarButton("  📋  All Tenders",     ref btnY);
            btnAddTender      = MakeSidebarButton("  ➕  Add Tender",      ref btnY);
            btnSearch         = MakeSidebarButton("  🔍  Search",          ref btnY);
            btnDeadlines      = MakeSidebarButton("  ⏰  Deadlines",       ref btnY);
            btnUsers          = MakeSidebarButton("  👤  Users",           ref btnY);
            btnNotifications  = MakeSidebarButton("  🔔  Notifications",   ref btnY);

            sidebarPanel.Controls.AddRange(new Control[]
            {
                btnDashboard, btnTenders, btnAddTender,
                btnSearch, btnDeadlines, btnUsers, btnNotifications
            });

            // Wire sidebar button clicks
            btnDashboard.Click     += (s, e) => { ShowPanel(new DashboardPanel(this));      SetActiveButton(btnDashboard);     SetStatus("Dashboard"); };
            btnTenders.Click       += (s, e) => { ShowPanel(new TendersPanel(this));         SetActiveButton(btnTenders);       SetStatus("All Tenders"); };
            btnAddTender.Click     += (s, e) => { ShowPanel(new AddTenderPanel(this));       SetActiveButton(btnAddTender);     SetStatus("Add New Tender"); };
            btnSearch.Click        += (s, e) => { ShowPanel(new SearchPanel(this));          SetActiveButton(btnSearch);        SetStatus("Search Tenders"); };
            btnDeadlines.Click     += (s, e) => { ShowPanel(new DeadlinesPanel(this));       SetActiveButton(btnDeadlines);     SetStatus("Upcoming Deadlines"); };
            btnUsers.Click         += (s, e) => { ShowPanel(new UsersPanel(this));           SetActiveButton(btnUsers);         SetStatus("User Management"); };
            btnNotifications.Click += (s, e) => { ShowPanel(new NotificationsPanel(this));   SetActiveButton(btnNotifications); SetStatus("Notifications"); };

            // Assemble layout
            Controls.Add(contentPanel);
            Controls.Add(sidebarPanel);
            Controls.Add(headerPanel);
            Controls.Add(statusPanel);

            // Save on close
            FormClosing += (s, e) => SaveData();
        }

        private Button MakeSidebarButton(string text, ref int y)
        {
            var btn = new Button
            {
                Text      = text,
                Location  = new Point(0, y),
                Size      = new Size(210, 44),
                FlatStyle = FlatStyle.Flat,
                BackColor = ColorPalette.SidebarBg,
                ForeColor = ColorPalette.SidebarText,
                Font      = new Font("Segoe UI", 10f),
                TextAlign = ContentAlignment.MiddleLeft,
                Cursor    = Cursors.Hand,
                Padding   = new Padding(8, 0, 0, 0)
            };
            btn.FlatAppearance.BorderSize    = 0;
            btn.FlatAppearance.MouseOverBackColor = ColorPalette.SidebarHover;
            y += 46;
            return btn;
        }
    }
}
