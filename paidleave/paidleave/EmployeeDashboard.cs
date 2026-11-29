using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace paidleave
{
    public partial class EmployeeDashboard : Form
    {
        private Label lblSubtitle = null!, lblBalance = null!, lblDuration = null!;
        private Label lblPending = null!, lblApproved = null!, lblRejected = null!;
        private Label lblCount = null!, lblEmpty = null!, lblFeedback = null!;
        private DataGridView dgvMyRequests = null!;
        private DateTimePicker dtpStart = null!, dtpEnd = null!;
        private TextBox txtReason = null!;
        private Button btnSubmit = null!;
        private ComboBox statusFilter = null!;

        public EmployeeDashboard()
        {
            InitializeCustomComponents();
            LoadMyRequests();
            UpdateWelcomeText();
        }

        private void InitializeCustomComponents()
        {
            Text = "Paid Leave | My time off";
            ClientSize = new Size(1260, 780);
            MinimumSize = new Size(1100, 740);
            var content = Theme.Workspace(this, $"Hello, {Database.CurrentUser?.Username ?? "there"}.",
                "Make room for your next break.", "My time off", out lblSubtitle);
            content.RowCount = 3;
            content.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            content.RowStyles.Add(new RowStyle(SizeType.Absolute, 100));
            content.RowStyles.Add(new RowStyle(SizeType.Absolute, 16));
            content.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            var balance = Theme.CreateStatCard("Days available", Theme.Primary, out lblBalance);
            var pending = Theme.CreateStatCard("Pending requests", Theme.TextDark, out lblPending);
            var approved = Theme.CreateStatCard("Approved requests", Theme.TextDark, out lblApproved);
            var rejected = Theme.CreateStatCard("Rejected requests", Theme.TextDark, out lblRejected);
            content.Controls.Add(Theme.StatStrip(balance, pending, approved, rejected), 0, 0);

            // Width closes exactly: fluid history + 16px gap + 316px request form.
            var body = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 1,
                Margin = Padding.Empty, Padding = Padding.Empty
            };
            body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            body.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 16));
            body.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 316));
            body.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            body.Controls.Add(BuildHistoryPanel(), 0, 0);
            body.Controls.Add(BuildRequestCard(), 2, 0);
            content.Controls.Add(body, 0, 2);
        }

        private Panel BuildRequestCard()
        {
            var card = Theme.CreateCard();
            card.Dock = DockStyle.Fill;
            card.Padding = new Padding(18);
            // The form scrolls rather than clipping at smaller window sizes/high DPI.
            var scroll = new Panel { Dock = DockStyle.Fill, AutoScroll = true, BackColor = Theme.Raised };
            var fields = new Panel
            {
                Dock = DockStyle.Top, Size = new Size(268, 478), BackColor = Theme.Raised
            };
            scroll.Controls.Add(fields);
            card.Controls.Add(scroll);
            const int width = 268;
            // Fit explicitly after docking. This avoids negative anchor offsets while
            // WinForms is still constructing the initially small parent containers.
            void FitFields()
            {
                foreach (Control control in fields.Controls)
                    control.Width = Math.Max(120, fields.ClientSize.Width);
            }
            fields.Resize += (_, _) => FitFields();

            void LabelAt(string text, Font font, int y, int h = 24, Color? color = null)
            {
                var label = Theme.TextLabel(text, font, color);
                label.SetBounds(0, y, width, h);
                fields.Controls.Add(label);
            }
            LabelAt("Request time off", Theme.Section, 0, 30);
            LabelAt("Start date", Theme.SmallBold, 46);
            dtpStart = new DateTimePicker
            {
                Format = DateTimePickerFormat.Custom, CustomFormat = "ddd, dd MMM yyyy",
                Font = Theme.Input, MinDate = DateTime.Today, AccessibleName = "Start date",
                TabIndex = 0
            };
            dtpStart.SetBounds(0, 74, width, 32);
            LabelAt("End date", Theme.SmallBold, 122);
            dtpEnd = new DateTimePicker
            {
                Format = DateTimePickerFormat.Custom, CustomFormat = "ddd, dd MMM yyyy",
                Font = Theme.Input, MinDate = DateTime.Today, AccessibleName = "End date",
                TabIndex = 1
            };
            dtpEnd.SetBounds(0, 150, width, 32);
            LabelAt("Reason for your leave", Theme.SmallBold, 198);
            txtReason = new TextBox
            {
                Multiline = true, PlaceholderText = "A family trip, a little downtime...",
                ScrollBars = ScrollBars.Vertical, AccessibleName = "Reason for leave", TabIndex = 0
            };
            var reasonField = Theme.TextField(txtReason, width, 82);
            reasonField.SetBounds(0, 226, width, 82);
            reasonField.TabIndex = 2;
            lblDuration = Theme.TextLabel("", Theme.Small, Theme.TextMuted);
            lblDuration.SetBounds(0, 322, width, 54);
            btnSubmit = Theme.CreateButton("Send leave request", Theme.TextDark, width, 42);
            btnSubmit.SetBounds(0, 384, width, 42);
            btnSubmit.TabIndex = 3;
            btnSubmit.Click += BtnSubmit_Click;
            lblFeedback = Theme.TextLabel("", Theme.Small, Theme.Success);
            lblFeedback.SetBounds(0, 438, width, 40);
            fields.Controls.AddRange(new Control[]
            {
                dtpStart, dtpEnd, reasonField, lblDuration, btnSubmit, lblFeedback
            });
            FitFields();
            dtpStart.ValueChanged += (_, _) =>
            {
                if (dtpEnd.Value.Date < dtpStart.Value.Date) dtpEnd.Value = dtpStart.Value;
                UpdateDuration();
                lblFeedback.Text = "";
            };
            dtpEnd.ValueChanged += (_, _) => { UpdateDuration(); lblFeedback.Text = ""; };
            UpdateDuration();
            return card;
        }

        private Panel BuildHistoryPanel()
        {
            var panel = new Panel { Dock = DockStyle.Fill, Margin = Padding.Empty, BackColor = Theme.Surface };
            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4,
                Margin = Padding.Empty, Padding = Padding.Empty
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 46));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
            var title = Theme.TextLabel("Your leave requests", Theme.Section);
            title.Dock = DockStyle.Fill;
            var toolbar = new Panel { Dock = DockStyle.Fill, Margin = Padding.Empty };
            lblCount = Theme.TextLabel("", Theme.Small, Theme.TextMuted);
            lblCount.SetBounds(0, 5, 260, 26);
            statusFilter = Theme.StatusFilter();
            statusFilter.Location = new Point(0, 0);
            statusFilter.Dock = DockStyle.Right;
            statusFilter.SelectedIndexChanged += (_, _) => LoadMyRequests();
            toolbar.Controls.AddRange(new Control[] { lblCount, statusFilter });
            dgvMyRequests = new DataGridView { AccessibleName = "My leave requests" };
            Theme.StyleGrid(dgvMyRequests);
            dgvMyRequests.DataBindingComplete += (_, _) =>
            {
                foreach (string name in new[] { "EmployeeName", "Id" })
                    if (dgvMyRequests.Columns[name] is DataGridViewColumn column) column.Visible = false;
            };
            lblEmpty = Theme.TextLabel("", Theme.Body, Theme.TextMuted);
            var note = Theme.TextLabel("Balances change when a request is approved.", Theme.Small, Theme.TextMuted);
            note.Dock = DockStyle.Fill;
            note.TextAlign = ContentAlignment.BottomLeft;
            layout.Controls.Add(title, 0, 0);
            layout.Controls.Add(toolbar, 0, 1);
            layout.Controls.Add(Theme.GridHost(dgvMyRequests, lblEmpty), 0, 2);
            layout.Controls.Add(note, 0, 3);
            panel.Controls.Add(layout);
            return panel;
        }

        private void UpdateDuration()
        {
            int days = (dtpEnd.Value.Date - dtpStart.Value.Date).Days + 1;
            int remaining = Database.CurrentUser?.VacationDaysRemaining ?? 0;
            bool valid = days > 0 && days <= remaining;
            lblDuration.ForeColor = valid ? Theme.TextMuted : Theme.Danger;
            lblDuration.Text = days < 1 ? "End date must be on or after the start date."
                : days > remaining ? $"{days} calendar days selected.\nYour available balance is {remaining} days."
                : $"{days} calendar day{(days == 1 ? "" : "s")} selected, including weekends.\nAfter approval: {remaining - days} days available.";
        }

        private void UpdateWelcomeText()
        {
            if (Database.CurrentUser == null) return;
            int days = Database.CurrentUser.VacationDaysRemaining;
            lblBalance.Text = days.ToString("N0");
            lblSubtitle.Text = $"{DateTime.Today:dddd, dd MMMM yyyy}  |  Your personal leave workspace";
            UpdateDuration();
        }

        private void LoadMyRequests()
        {
            var all = Database.LeaveRequests
                .Where(r => r.EmployeeName == Database.CurrentUser?.Username).ToList();
            var visible = all.Where(r => Theme.MatchesStatus(r, statusFilter.SelectedIndex))
                .OrderByDescending(r => r.StartDate).ToList();
            dgvMyRequests.DataSource = null;
            dgvMyRequests.DataSource = visible;
            lblPending.Text = all.Count(r => r.Status == RequestStatus.Pending).ToString("N0");
            lblApproved.Text = all.Count(r => r.Status == RequestStatus.Approved).ToString("N0");
            lblRejected.Text = all.Count(r => r.Status == RequestStatus.Rejected).ToString("N0");
            lblCount.Text = $"{visible.Count} of {all.Count} requests";
            lblEmpty.Text = all.Count == 0
                ? "Your next break starts with a request.\nChoose your dates in the form to get started."
                : "No requests with this decision.\nChoose another filter to see more.";
            lblEmpty.Visible = visible.Count == 0;
            if (lblEmpty.Visible) lblEmpty.BringToFront();
        }

        private void BtnSubmit_Click(object? sender, EventArgs e)
        {
            DateTime start = dtpStart.Value.Date;
            DateTime end = dtpEnd.Value.Date;
            string reason = txtReason.Text.Trim();
            if (end < start)
            {
                MessageBox.Show("End date cannot be earlier than start date.", "Check your dates",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(reason))
            {
                lblFeedback.ForeColor = Theme.Danger;
                lblFeedback.Text = "Please add a short reason for your leave.";
                txtReason.Focus();
                return;
            }
            int requestedDays = (end - start).Days + 1;
            if (Database.CurrentUser == null) return;
            if (requestedDays > Database.CurrentUser.VacationDaysRemaining)
            {
                MessageBox.Show($"Requested: {requestedDays} days\nAvailable: {Database.CurrentUser.VacationDaysRemaining} days",
                    "Not enough leave available", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int newId = Database.LeaveRequests.Count > 0 ? Database.LeaveRequests.Max(r => r.Id) + 1 : 1;
            Database.LeaveRequests.Add(new LeaveRequest
            {
                Id = newId, EmployeeName = Database.CurrentUser.Username,
                StartDate = start, EndDate = end, Reason = reason, Status = RequestStatus.Pending
            });
            Database.SaveData();
            txtReason.Clear();
            statusFilter.SelectedIndex = 0;
            LoadMyRequests();
            UpdateWelcomeText();
            lblFeedback.ForeColor = Theme.Success;
            lblFeedback.Text = "Request sent. Waiting for approval.";
        }
    }
}
