// Forms/AddTenderPanel.cs
// Form for adding a new tender OR editing an existing one.
// When editing, the existing tender is passed to the constructor.

using System;
using System.Drawing;
using System.Windows.Forms;
using TenderAlertSystem.Models;

namespace TenderAlertSystem.Forms
{
    public class AddTenderPanel : UserControl
    {
        private MainForm    main;
        private Tender?     editTender;   // null = Add mode, non-null = Edit mode
        private bool        isEditMode;

        // Input controls
        private TextBox tbID, tbTitle, tbDept, tbLoc, tbBudget, tbDesc;
        private ComboBox cbCategory;
        private DateTimePicker dtpPub, dtpClose;
        private Label   statusMsg;

        private static readonly string[] Categories =
            { "IT", "Construction", "Medical Equipment", "Office Supplies", "Transportation", "Electrical Equipment", "Other" };

        public AddTenderPanel(MainForm mainForm, Tender? tender = null)
        {
            main       = mainForm;
            editTender = tender;
            isEditMode = tender != null;
            BackColor  = ColorPalette.Background;
            Padding    = new Padding(24, 20, 24, 20);
            BuildUI();
        }

        private void BuildUI()
        {
            string pageTitle = isEditMode ? "Edit Tender" : "Add New Tender";
            string pageSub   = isEditMode ? $"Updating record: {editTender!.TenderID}" : "Create a new government tender record";

            var heading = UIHelper.MakeHeading(pageTitle);
            heading.Location = new Point(0, 0);
            Controls.Add(heading);

            var sub = UIHelper.MakeSubHeading(pageSub);
            sub.Location = new Point(0, 32);
            Controls.Add(sub);

            // ---- Form card ----
            var card = UIHelper.MakeCard(24);
            card.Location = new Point(0, 65);
            card.Size     = new Size(700, 490);
            Controls.Add(card);

            // Helper: add a labeled row inside the card
            int rowY = 10;
            Control AddRow(string label, Control input)
            {
                var lbl = new Label
                {
                    Text      = label,
                    Font      = new Font("Segoe UI", 9f, FontStyle.Bold),
                    ForeColor = ColorPalette.TextMid,
                    Location  = new Point(0, rowY + 3),
                    Width     = 160
                };
                input.Location = new Point(165, rowY);
                card.Controls.Add(lbl);
                card.Controls.Add(input);
                rowY += input.Height + 14;
                return input;
            }

            // Build input controls
            tbID       = UIHelper.MakeTextBox(220);
            tbTitle    = UIHelper.MakeTextBox(400);
            tbDept     = UIHelper.MakeTextBox(320);
            cbCategory = UIHelper.MakeComboBox(220);
            tbLoc      = UIHelper.MakeTextBox(220);
            tbBudget   = UIHelper.MakeTextBox(220);
            dtpPub     = UIHelper.MakeDatePicker(200);
            dtpClose   = UIHelper.MakeDatePicker(200);
            tbDesc     = UIHelper.MakeTextBox(400);
            tbDesc.Multiline  = true;
            tbDesc.Height     = 70;
            tbDesc.ScrollBars = ScrollBars.Vertical;

            foreach (string cat in Categories)
                cbCategory.Items.Add(cat);

            AddRow("Tender ID *",      tbID);
            AddRow("Title *",          tbTitle);
            AddRow("Department *",     tbDept);
            AddRow("Category *",       cbCategory);
            AddRow("Location *",       tbLoc);
            AddRow("Budget (PKR) *",   tbBudget);
            AddRow("Publication Date", dtpPub);
            AddRow("Closing Date *",   dtpClose);
            AddRow("Description",      tbDesc);

            if (isEditMode)
            {
                // Pre-fill fields
                tbID.Text    = editTender!.TenderID;
                tbID.Enabled = false; // Cannot change ID
                tbTitle.Text = editTender.Title;
                tbDept.Text  = editTender.Department;
                cbCategory.Text = editTender.Category;
                if (cbCategory.SelectedIndex < 0) cbCategory.Items.Add(editTender.Category);
                cbCategory.Text = editTender.Category;
                tbLoc.Text   = editTender.Location;
                tbBudget.Text= editTender.EstimatedBudget.ToString();
                dtpPub.Value = editTender.PublicationDate;
                dtpClose.Value = editTender.ClosingDate;
                tbDesc.Text  = editTender.Description;
            }
            else
            {
                dtpPub.Value   = DateTime.Today;
                dtpClose.Value = DateTime.Today.AddDays(30);
                cbCategory.SelectedIndex = 0;
            }

            // ---- Status message ----
            statusMsg = new Label
            {
                Location  = new Point(0, rowY + 4),
                AutoSize  = true,
                Font      = new Font("Segoe UI", 9f),
                ForeColor = ColorPalette.Danger
            };
            card.Controls.Add(statusMsg);

            // ---- Buttons ----
            var btnFlow = new FlowLayoutPanel
            {
                Location      = new Point(0, rowY + 28),
                Size          = new Size(640, 44),
                BackColor     = ColorPalette.CardBg,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents  = false
            };

            string saveTxt = isEditMode ? "💾  Save Changes" : "✅  Add Tender";
            var btnSave   = UIHelper.MakePrimaryButton(saveTxt, 150);
            var btnClear  = UIHelper.MakeSecondaryButton("✕  Clear", 90);
            var btnCancel = UIHelper.MakeSecondaryButton("Cancel",    90);

            btnFlow.Controls.AddRange(new Control[] { btnSave, btnClear, btnCancel });
            card.Controls.Add(btnFlow);

            btnSave.Click   += SaveClicked;
            btnClear.Click  += (s, e) => ClearForm();
            btnCancel.Click += (s, e) => main.ShowPanel(new TendersPanel(main));
        }

        private void SaveClicked(object? sender, EventArgs e)
        {
            statusMsg.Text = "";

            // Validate
            if (string.IsNullOrWhiteSpace(tbID.Text))    { statusMsg.Text = "Tender ID is required.";    return; }
            if (string.IsNullOrWhiteSpace(tbTitle.Text)) { statusMsg.Text = "Title is required.";        return; }
            if (string.IsNullOrWhiteSpace(tbDept.Text))  { statusMsg.Text = "Department is required.";   return; }
            if (cbCategory.SelectedItem == null && string.IsNullOrWhiteSpace(cbCategory.Text))
                                                          { statusMsg.Text = "Category is required.";    return; }
            if (string.IsNullOrWhiteSpace(tbLoc.Text))   { statusMsg.Text = "Location is required.";    return; }

            if (!decimal.TryParse(tbBudget.Text, out decimal budget) || budget < 0)
            {
                statusMsg.Text = "Enter a valid non-negative budget.";
                return;
            }

            if (dtpClose.Value < dtpPub.Value)
            {
                statusMsg.Text = "Closing date cannot be before publication date.";
                return;
            }

            string category = cbCategory.SelectedItem?.ToString() ?? cbCategory.Text;

            try
            {
                var tender = new Tender(
                    tbID.Text.Trim().ToUpper(),
                    tbTitle.Text.Trim(),
                    tbDept.Text.Trim(),
                    category,
                    tbLoc.Text.Trim(),
                    budget,
                    dtpPub.Value,
                    dtpClose.Value,
                    tbDesc.Text.Trim()
                );

                bool ok;
                if (isEditMode)
                    ok = main.TenderMgr.UpdateTender(editTender!.TenderID, tender);
                else
                {
                    ok = main.TenderMgr.AddTender(tender);
                    if (ok) main.AlertMgr.CheckAndNotify(tender);
                }

                if (ok)
                {
                    main.SaveData();
                    string msg = isEditMode ? $"Tender '{tender.TenderID}' updated." : $"Tender '{tender.TenderID}' added.";
                    main.SetStatus(msg);
                    MessageBox.Show(msg, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    main.ShowPanel(new TendersPanel(main));
                }
            }
            catch (ArgumentException ex)
            {
                statusMsg.Text = ex.Message;
            }
        }

        private void ClearForm()
        {
            tbID.Text    = "";
            tbTitle.Text = "";
            tbDept.Text  = "";
            cbCategory.SelectedIndex = 0;
            tbLoc.Text   = "";
            tbBudget.Text= "";
            dtpPub.Value = DateTime.Today;
            dtpClose.Value = DateTime.Today.AddDays(30);
            tbDesc.Text  = "";
            statusMsg.Text = "";
        }
    }
}
