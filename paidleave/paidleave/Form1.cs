using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace paidleave
{
    public partial class Form1 : Form
    {
        private TextBox txtUsername = null!;
        private TextBox txtPassword = null!;
        private Button btnLogin = null!;
        private Label lblError = null!;

        public Form1()
        {
            InitializeComponentManually();
        }

        private void InitializeComponentManually()
        {
            Text = "Paid Leave | Sign in";
            Font = Theme.Body;
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(980, 660);
            MinimumSize = new Size(920, 700);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Theme.Background;
            Padding = new Padding(24);

            // Balanced desktop composition: 48% product story, 52% sign-in sheet.
            var root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1,
                Margin = Padding.Empty, Padding = Padding.Empty
            };
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 48));
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 52));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            var story = new Panel
            {
                Dock = DockStyle.Fill, Size = new Size(390, 610),
                Margin = new Padding(16, 0, 32, 0)
            };
            var mark = new BrandMark { Location = new Point(0, 20), Size = new Size(36, 36) };
            var brand = Theme.TextLabel("Paid Leave", Theme.Section);
            brand.SetBounds(48, 22, 260, 32);
            var title = Theme.TextLabel("Good work.\nWell-earned time off.", Theme.Hero);
            title.SetBounds(0, 146, 390, 122);
            title.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            var intro = Theme.TextLabel("Make space for what matters.\nPlan your leave and keep every decision\nin one shared place.", Theme.Body, Theme.TextMuted);
            intro.SetBounds(2, 282, 375, 86);
            intro.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            // A typographic workflow, not a fake dashboard or invented metric.
            var process = new Panel { Dock = DockStyle.Bottom, Height = 132 };
            var line = Theme.TextLabel("Request. Review. Recharge.", Theme.Section);
            line.SetBounds(2, 20, 360, 32);
            var detail = Theme.TextLabel("Your dates, your reason, a clear answer.\nLess admin between you and your next break.", Theme.Small, Theme.TextMuted);
            detail.SetBounds(2, 60, 360, 60);
            process.Controls.AddRange(new Control[] { line, detail });
            story.Controls.AddRange(new Control[] { mark, brand, title, intro, process });

            var sheet = new SoftPanel
            {
                Dock = DockStyle.Fill, BackColor = Theme.Surface, Radius = 22,
                Margin = Padding.Empty
            };
            var form = new Panel { Size = new Size(350, 520), BackColor = Theme.Surface };
            sheet.Controls.Add(form);
            sheet.Resize += (_, _) =>
            {
                form.Left = Math.Max(24, (sheet.ClientSize.Width - form.Width) / 2);
                form.Top = Math.Max(24, (sheet.ClientSize.Height - form.Height) / 2);
                form.Width = Math.Min(350, sheet.ClientSize.Width - 48);
            };
            var heading = Theme.TextLabel("Sign in", Theme.Title);
            heading.SetBounds(0, 0, 340, 48);
            var sub = Theme.TextLabel("Your next break starts here.", Theme.Body, Theme.TextMuted);
            sub.SetBounds(2, 54, 340, 30);

            var userLabel = Theme.TextLabel("&Username", Theme.BodyBold);
            userLabel.UseMnemonic = true;
            userLabel.SetBounds(2, 112, 330, 24);
            txtUsername = new TextBox { PlaceholderText = "Enter your username", TabIndex = 0, AccessibleName = "Username" };
            var userField = Theme.TextField(txtUsername, 350);
            userField.SetBounds(0, 142, 350, 44);
            userField.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            var passLabel = Theme.TextLabel("&Password", Theme.BodyBold);
            passLabel.UseMnemonic = true;
            passLabel.SetBounds(2, 208, 330, 24);
            txtPassword = new TextBox
            {
                PlaceholderText = "Enter your password", UseSystemPasswordChar = true,
                TabIndex = 0, AccessibleName = "Password"
            };
            var passField = Theme.TextField(txtPassword, 350);
            passField.SetBounds(0, 238, 350, 44);
            passField.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            var showPassword = new CheckBox
            {
                Text = "Show password", Font = Theme.Small, ForeColor = Theme.TextMuted,
                Location = new Point(0, 296), AutoSize = true, TabIndex = 4
            };
            showPassword.CheckedChanged += (_, _) => txtPassword.UseSystemPasswordChar = !showPassword.Checked;

            lblError = Theme.TextLabel("", Theme.Small, Theme.Danger);
            lblError.SetBounds(0, 330, 350, 36);
            lblError.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnLogin = Theme.CreateButton("Sign in", Theme.TextDark, 350, 46);
            btnLogin.SetBounds(0, 374, 350, 46);
            btnLogin.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnLogin.TabIndex = 5;
            btnLogin.Click += btnLogin_Click;

            var demo = Theme.TextLabel("Demo access\nEmployee: employee / 123\nAdministrator: ceo / 123", Theme.Small, Theme.TextMuted);
            demo.SetBounds(2, 444, 346, 76);
            form.Controls.AddRange(new Control[]
            {
                heading, sub, userLabel, userField, passLabel, passField,
                showPassword, lblError, btnLogin, demo
            });
            userField.TabIndex = 1;
            passField.TabIndex = 3;
            userLabel.TabIndex = 0;
            passLabel.TabIndex = 2;
            root.Controls.Add(story, 0, 0);
            root.Controls.Add(sheet, 1, 0);
            Controls.Add(root);
            AcceptButton = btnLogin;
            Shown += (_, _) => txtUsername.Focus();
        }

        private void btnLogin_Click(object? sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();
            var user = Database.Users.FirstOrDefault(u =>
                u.Username.Equals(username, StringComparison.OrdinalIgnoreCase) && u.CheckPassword(password));
            if (user == null)
            {
                lblError.Text = "Those details don't match. Please try again.";
                txtPassword.Clear();
                txtPassword.Focus();
                return;
            }

            lblError.Text = "";
            Database.CurrentUser = user;
            Hide();
            using Form dashboard = user.UserRole == Role.CEO ? new CeoDashboard() : new EmployeeDashboard();
            DialogResult result = dashboard.ShowDialog();
            if (result == DialogResult.Retry)
            {
                Database.CurrentUser = null;
                txtPassword.Clear();
                Show();
                txtUsername.Focus();
            }
            else Close();
        }
    }
}
