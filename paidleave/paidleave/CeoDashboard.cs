using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace paidleave
{
    public partial class CeoDashboard : Form
    {
        private DataGridView dgvAllRequests = null!;
        private Button btnApprove = null!, btnReject = null!;
        private Label lblPending = null!, lblApproved = null!, lblRejected = null!, lblTotal = null!;
        private Label lblSubtitle = null!, lblCount = null!, lblEmpty = null!, lblDetail = null!, lblDecision = null!;
        private TextBox txtSearch = null!;
        private ComboBox statusFilter = null!;
        private bool binding;

        public CeoDashboard()
        {
            InitializeCustomComponents();
            LoadAllRequests();
        }

        private void InitializeCustomComponents()
        {
            Text = "Paid Leave | Leave approvals";
            ClientSize = new Size(1360, 780);
            MinimumSize = new Size(1160, 740);
            var content = Theme.Workspace(this, "Leave approvals", "",
                "Leave approvals", out lblSubtitle);
            content.RowCount = 3;
            content.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            content.RowStyles.Add(new RowStyle(SizeType.Absolute, 100));
            content.RowStyles.Add(new RowStyle(SizeType.Absolute, 16));
            content.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            content.Controls.Add(Theme.StatStrip(
                Theme.CreateStatCard("Awaiting a decision", Theme.Warning, out lblPending),
                Theme.CreateStatCard("Approved requests", Theme.TextDark, out lblApproved),
                Theme.CreateStatCard("Rejected requests", Theme.TextDark, out lblRejected),
                Theme.CreateStatCard("Company requests", Theme.TextDark, out lblTotal)), 0, 0);

            // Shared edges: fluid table + 16px gap + 276px decision panel.
            var body = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 1,
                Margin = Padding.Empty, Padding = Padding.Empty
            };
            body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            body.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 16));
            body.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 276));
            body.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            body.Controls.Add(BuildRequests(), 0, 0);
            body.Controls.Add(BuildDecisionPanel(), 2, 0);
            content.Controls.Add(body, 0, 2);
        }

        private Control BuildRequests()
        {
            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4,
                Margin = Padding.Empty, Padding = Padding.Empty
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 56));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
            var titleRow = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Margin = Padding.Empty
            };
            titleRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            titleRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 96));
            var title = Theme.TextLabel("Company requests", Theme.Section);
            title.Dock = DockStyle.Fill;
            var refresh = Theme.SecondaryButton("Refresh", 92);
            refresh.Height = 30;
            refresh.Click += (_, _) => LoadAllRequests();
            titleRow.Controls.Add(title, 0, 0);
            titleRow.Controls.Add(refresh, 1, 0);

            var toolbar = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 1,
                Margin = Padding.Empty, Padding = new Padding(0, 6, 0, 10)
            };
            toolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            toolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 12));
            toolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150));
            txtSearch = new TextBox
            {
                PlaceholderText = "Find an employee or reason",
                AccessibleName = "Search employee or reason"
            };
            var search = Theme.TextField(txtSearch, 240, 38);
            search.Dock = DockStyle.Fill;
            search.Margin = Padding.Empty;
            txtSearch.TextChanged += (_, _) => LoadAllRequests();
            statusFilter = Theme.StatusFilter();
            statusFilter.Dock = DockStyle.Top;
            statusFilter.Margin = new Padding(0, 5, 0, 0);
            statusFilter.SelectedIndexChanged += (_, _) => LoadAllRequests();
            toolbar.Controls.Add(search, 0, 0);
            toolbar.Controls.Add(statusFilter, 2, 0);

            dgvAllRequests = new DataGridView { AccessibleName = "Company leave requests" };
            Theme.StyleGrid(dgvAllRequests);
            dgvAllRequests.SelectionChanged += (_, _) => { if (!binding) UpdateSelection(); };
            // Double-click selects; approval always uses an explicit, confirmed action.
            dgvAllRequests.DataBindingComplete += (_, _) =>
            {
                // Full reason is displayed in the decision panel, leaving room for names.
                if (dgvAllRequests.Columns["Reason"] is DataGridViewColumn reason) reason.Visible = false;
                if (dgvAllRequests.Columns["Id"] is DataGridViewColumn id) id.Visible = false;
            };
            lblEmpty = Theme.TextLabel("", Theme.Body, Theme.TextMuted);
            lblCount = Theme.TextLabel("", Theme.Small, Theme.TextMuted);
            lblCount.Dock = DockStyle.Fill;
            lblCount.TextAlign = ContentAlignment.BottomLeft;
            layout.Controls.Add(titleRow, 0, 0);
            layout.Controls.Add(toolbar, 0, 1);
            layout.Controls.Add(Theme.GridHost(dgvAllRequests, lblEmpty), 0, 2);
            layout.Controls.Add(lblCount, 0, 3);
            return layout;
        }

        private Panel BuildDecisionPanel()
        {
            var panel = Theme.CreateCard();
            panel.Dock = DockStyle.Fill;
            panel.Padding = new Padding(18);
            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4,
                Margin = Padding.Empty, Padding = Padding.Empty, BackColor = Theme.Raised
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 96));
            var title = Theme.TextLabel("Request details", Theme.Section);
            title.Dock = DockStyle.Fill;
            // A scrollable label keeps long reasons readable without a modal dialog.
            var scroller = new Panel { Dock = DockStyle.Fill, AutoScroll = true, Margin = Padding.Empty };
            lblDetail = Theme.TextLabel("", Theme.Body, Theme.TextMuted);
            lblDetail.AutoSize = true;
            lblDetail.AutoEllipsis = false;
            lblDetail.MaximumSize = new Size(220, 0);
            scroller.Resize += (_, _) => lblDetail.MaximumSize = new Size(Math.Max(100, scroller.ClientSize.Width - 18), 0);
            scroller.Controls.Add(lblDetail);
            lblDecision = Theme.TextLabel("", Theme.Small, Theme.TextMuted);
            lblDecision.Dock = DockStyle.Fill;
            var buttons = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2,
                Margin = Padding.Empty, BackColor = Theme.Raised
            };
            buttons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            buttons.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            buttons.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            btnApprove = Theme.CreateButton("Approve request", Theme.TextDark);
            btnApprove.Dock = DockStyle.Fill;
            btnApprove.Margin = new Padding(0, 0, 0, 6);
            btnApprove.Click += (_, _) => UpdateSelectedRequestStatus(RequestStatus.Approved);
            btnReject = Theme.SecondaryButton("Reject request");
            btnReject.Dock = DockStyle.Fill;
            btnReject.Margin = new Padding(0, 4, 0, 0);
            btnReject.ForeColor = Theme.Danger;
            btnReject.BackColor = Color.FromArgb(240, 231, 227);
            btnReject.Click += (_, _) => UpdateSelectedRequestStatus(RequestStatus.Rejected);
            buttons.Controls.Add(btnApprove, 0, 0);
            buttons.Controls.Add(btnReject, 0, 1);
            layout.Controls.Add(title, 0, 0);
            layout.Controls.Add(scroller, 0, 1);
            layout.Controls.Add(lblDecision, 0, 2);
            layout.Controls.Add(buttons, 0, 3);
            panel.Controls.Add(layout);
            return panel;
        }

        private LeaveRequest? SelectedRequest()
            => dgvAllRequests.SelectedRows.Count == 0 ? null
                : dgvAllRequests.SelectedRows[0].DataBoundItem as LeaveRequest;

        private void UpdateSelection()
        {
            var request = SelectedRequest();
            bool actionable = request?.Status == RequestStatus.Pending;
            btnApprove.Enabled = btnReject.Enabled = actionable;
            if (request == null)
            {
                lblDetail.Text = "Select a request to review its dates,\nreason and leave balance.";
                lblDecision.Text = "Choose a row to get started.";
                return;
            }
            int days = (request.EndDate.Date - request.StartDate.Date).Days + 1;
            var employee = Database.Users.FirstOrDefault(u => u.Username == request.EmployeeName);
            string balance = employee == null ? "Employee balance unavailable."
                : $"Current balance: {employee.VacationDaysRemaining} days";
            lblDetail.Text = $"{request.EmployeeName}\nRequest #{request.Id}\n\n"
                + $"{request.StartDate:dd MMM yyyy} to\n{request.EndDate:dd MMM yyyy}\n"
                + $"{days} calendar day{(days == 1 ? "" : "s")}, including weekends\n\n"
                + $"Reason\n{request.Reason}\n\n{balance}";
            lblDecision.Text = actionable ? "Pending your decision."
                : $"Already {request.Status.ToString().ToLowerInvariant()}.";
        }

        private void LoadAllRequests()
        {
            var all = Database.LeaveRequests;
            string query = txtSearch.Text.Trim();
            var visible = all.Where(r => Theme.MatchesStatus(r, statusFilter.SelectedIndex))
                .Where(r => query.Length == 0
                    || r.EmployeeName.Contains(query, StringComparison.OrdinalIgnoreCase)
                    || r.Reason.Contains(query, StringComparison.OrdinalIgnoreCase))
                .OrderBy(r => r.Status != RequestStatus.Pending).ThenBy(r => r.StartDate).ToList();
            binding = true;
            try
            {
                dgvAllRequests.DataSource = null;
                dgvAllRequests.DataSource = visible;
                dgvAllRequests.ClearSelection();
            }
            finally { binding = false; }
            int pending = all.Count(r => r.Status == RequestStatus.Pending);
            lblPending.Text = pending.ToString("N0");
            lblApproved.Text = all.Count(r => r.Status == RequestStatus.Approved).ToString("N0");
            lblRejected.Text = all.Count(r => r.Status == RequestStatus.Rejected).ToString("N0");
            lblTotal.Text = all.Count.ToString("N0");
            lblSubtitle.Text = pending == 0 ? "You're all caught up. No requests are waiting for a decision."
                : $"{pending} request{(pending == 1 ? "" : "s")} waiting for your decision.";
            lblCount.Text = $"{visible.Count} of {all.Count} company requests";
            lblEmpty.Text = all.Count == 0 ? "No leave requests yet.\nNew employee requests will appear here."
                : "No matching requests.\nTry another name, reason or decision.";
            lblEmpty.Visible = visible.Count == 0;
            if (lblEmpty.Visible) lblEmpty.BringToFront();
            UpdateSelection();
        }

        private void UpdateSelectedRequestStatus(RequestStatus newStatus)
        {
            var request = SelectedRequest();
            if (request == null || request.Status != RequestStatus.Pending) return;
            int days = (request.EndDate - request.StartDate).Days + 1;
            string verb = newStatus == RequestStatus.Approved ? "Approve" : "Reject";
            var confirm = MessageBox.Show(
                $"{verb} request #{request.Id} from {request.EmployeeName}?\n\n"
                + $"{request.StartDate:dd MMM yyyy} to {request.EndDate:dd MMM yyyy}\n"
                + $"{days} calendar day{(days == 1 ? "" : "s")}",
                $"{verb} leave request", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            // Existing approval rules and JSON storage are intentionally unchanged.
            request.Status = newStatus;
            if (newStatus == RequestStatus.Approved)
            {
                var employee = Database.Users.FirstOrDefault(u => u.Username == request.EmployeeName);
                if (employee != null)
                    employee.VacationDaysRemaining = Math.Max(0, employee.VacationDaysRemaining - days);
            }
            Database.SaveData();
            LoadAllRequests();
        }
    }
}
