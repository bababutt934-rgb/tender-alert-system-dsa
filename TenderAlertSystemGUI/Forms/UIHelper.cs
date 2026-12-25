// Forms/UIHelper.cs
// Reusable factory methods for consistent-looking controls across all panels.

using System;
using System.Drawing;
using System.Windows.Forms;

namespace TenderAlertSystem.Forms
{
    public static class UIHelper
    {
        // ---- Section heading label ----
        public static Label MakeHeading(string text)
        {
            return new Label
            {
                Text      = text,
                Font      = new Font("Segoe UI", 16f, FontStyle.Bold),
                ForeColor = ColorPalette.TextDark,
                AutoSize  = true,
                Margin    = new Padding(0, 0, 0, 4)
            };
        }

        // ---- Sub-heading label ----
        public static Label MakeSubHeading(string text)
        {
            return new Label
            {
                Text      = text,
                Font      = new Font("Segoe UI", 9f),
                ForeColor = ColorPalette.TextMid,
                AutoSize  = true,
                Margin    = new Padding(0, 0, 0, 12)
            };
        }

        // ---- Simple text label ----
        public static Label MakeLabel(string text, bool bold = false)
        {
            return new Label
            {
                Text      = text,
                Font      = new Font("Segoe UI", 9f, bold ? FontStyle.Bold : FontStyle.Regular),
                ForeColor = ColorPalette.TextDark,
                AutoSize  = true
            };
        }

        // ---- Text input box ----
        public static TextBox MakeTextBox(int width = 320)
        {
            return new TextBox
            {
                Width       = width,
                Font        = new Font("Segoe UI", 10f),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor   = Color.White,
                ForeColor   = ColorPalette.TextDark
            };
        }

        // ---- Date picker ----
        public static DateTimePicker MakeDatePicker(int width = 200)
        {
            return new DateTimePicker
            {
                Width    = width,
                Font     = new Font("Segoe UI", 10f),
                Format   = DateTimePickerFormat.Short,
                MinDate  = new DateTime(2020, 1, 1),
                MaxDate  = new DateTime(2030, 12, 31)
            };
        }

        // ---- ComboBox ----
        public static ComboBox MakeComboBox(int width = 200)
        {
            return new ComboBox
            {
                Width         = width,
                Font          = new Font("Segoe UI", 10f),
                DropDownStyle = ComboBoxStyle.DropDownList,
                FlatStyle     = FlatStyle.Flat,
                BackColor     = Color.White
            };
        }

        // ---- Primary action button (blue) ----
        public static Button MakePrimaryButton(string text, int width = 130)
        {
            var btn = new Button
            {
                Text      = text,
                Width     = width,
                Height    = 36,
                FlatStyle = FlatStyle.Flat,
                BackColor = ColorPalette.Accent,
                ForeColor = Color.White,
                Font      = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Cursor    = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        // ---- Secondary button (outlined) ----
        public static Button MakeSecondaryButton(string text, int width = 110)
        {
            var btn = new Button
            {
                Text      = text,
                Width     = width,
                Height    = 36,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.White,
                ForeColor = ColorPalette.Accent,
                Font      = new Font("Segoe UI", 9.5f),
                Cursor    = Cursors.Hand
            };
            btn.FlatAppearance.BorderColor = ColorPalette.Accent;
            btn.FlatAppearance.BorderSize  = 1;
            return btn;
        }

        // ---- Danger button (red) ----
        public static Button MakeDangerButton(string text, int width = 110)
        {
            var btn = new Button
            {
                Text      = text,
                Width     = width,
                Height    = 36,
                FlatStyle = FlatStyle.Flat,
                BackColor = ColorPalette.Danger,
                ForeColor = Color.White,
                Font      = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Cursor    = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        // ---- Stat card (dashboard tile) ----
        public static Panel MakeStatCard(string title, string value, Color accent, int width = 180)
        {
            var card = new Panel
            {
                Width     = width,
                Height    = 100,
                BackColor = ColorPalette.CardBg,
                Padding   = new Padding(16, 12, 16, 12)
            };
            // Coloured top border
            card.Paint += (s, e) =>
            {
                e.Graphics.FillRectangle(new SolidBrush(accent), 0, 0, card.Width, 4);
            };

            var valLabel = new Label
            {
                Text      = value,
                Font      = new Font("Segoe UI", 22f, FontStyle.Bold),
                ForeColor = accent,
                AutoSize  = false,
                Width     = width - 32,
                Height    = 40,
                Location  = new Point(16, 18),
                TextAlign = ContentAlignment.MiddleLeft
            };
            var titleLbl = new Label
            {
                Text      = title,
                Font      = new Font("Segoe UI", 8.5f),
                ForeColor = ColorPalette.TextMid,
                AutoSize  = false,
                Width     = width - 32,
                Height    = 20,
                Location  = new Point(16, 60),
                TextAlign = ContentAlignment.MiddleLeft
            };
            card.Controls.Add(valLabel);
            card.Controls.Add(titleLbl);
            return card;
        }

        // ---- Styled DataGridView ----
        public static DataGridView MakeGrid()
        {
            var grid = new DataGridView
            {
                Dock                  = DockStyle.Fill,
                ReadOnly              = true,
                AllowUserToAddRows    = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                RowHeadersVisible     = false,
                BackgroundColor       = ColorPalette.Background,
                BorderStyle           = BorderStyle.None,
                Font                  = new Font("Segoe UI", 9f),
                CellBorderStyle       = DataGridViewCellBorderStyle.SingleHorizontal,
                GridColor             = ColorPalette.BorderLight,
                SelectionMode         = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode   = DataGridViewAutoSizeColumnsMode.Fill,
                RowTemplate           = { Height = 32 }
            };
            // Header style
            grid.ColumnHeadersDefaultCellStyle.BackColor = ColorPalette.SidebarBg;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font      = new Font("Segoe UI", 9f, FontStyle.Bold);
            grid.ColumnHeadersDefaultCellStyle.Padding   = new Padding(6, 0, 0, 0);
            grid.ColumnHeadersHeight = 36;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            grid.EnableHeadersVisualStyles = false;

            // Row style
            grid.DefaultCellStyle.BackColor          = ColorPalette.CardBg;
            grid.DefaultCellStyle.ForeColor          = ColorPalette.TextDark;
            grid.DefaultCellStyle.SelectionBackColor = ColorPalette.AccentLight;
            grid.DefaultCellStyle.SelectionForeColor = ColorPalette.TextDark;
            grid.DefaultCellStyle.Padding            = new Padding(6, 0, 0, 0);

            // Alternate row colour
            grid.AlternatingRowsDefaultCellStyle.BackColor = ColorPalette.RowAlt;

            return grid;
        }

        // ---- Card panel (white rounded-ish box) ----
        public static Panel MakeCard(int padding = 20)
        {
            return new Panel
            {
                BackColor = ColorPalette.CardBg,
                Padding   = new Padding(padding),
                Margin    = new Padding(0, 0, 0, 12)
            };
        }

        // ---- Horizontal rule ----
        public static Panel MakeHRule()
        {
            return new Panel
            {
                Height    = 1,
                Dock      = DockStyle.Top,
                BackColor = ColorPalette.BorderLight
            };
        }

        // ---- Apply drop shadow effect to a panel via Paint ----
        public static void AddShadow(Panel panel)
        {
            panel.Paint += (s, e) =>
            {
                using var pen = new Pen(Color.FromArgb(20, 0, 0, 0), 2);
                e.Graphics.DrawRectangle(pen, 1, 1, panel.Width - 3, panel.Height - 3);
            };
        }
    }
}
