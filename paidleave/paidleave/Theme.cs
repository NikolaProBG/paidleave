using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace paidleave
{
    // All screen colours, typography and reusable native controls live here.
    public static class Theme
    {
        public static readonly Color Primary = Color.FromArgb(27, 110, 102);
        public static readonly Color PrimaryDark = Color.FromArgb(20, 79, 73);
        public static readonly Color PrimarySoft = Color.FromArgb(226, 239, 232);
        public static readonly Color Background = Color.FromArgb(235, 240, 234);
        public static readonly Color Surface = Color.White;
        public static readonly Color Raised = Color.FromArgb(246, 248, 245);
        public static readonly Color TextDark = Color.FromArgb(31, 38, 33);
        public static readonly Color TextMuted = Color.FromArgb(93, 103, 95);
        public static readonly Color Border = Color.FromArgb(220, 226, 218);
        public static readonly Color Success = Color.FromArgb(36, 112, 75);
        public static readonly Color Danger = Color.FromArgb(166, 48, 46);
        public static readonly Color Warning = Color.FromArgb(142, 91, 22);
        public static readonly Color Neutral = Color.FromArgb(57, 67, 60);

        // Segoe UI ships with Windows. No font downloads or external UI packages.
        public static readonly Font Hero = new Font("Segoe UI", 27f, FontStyle.Regular);
        public static readonly Font Title = new Font("Segoe UI", 22f, FontStyle.Regular);
        public static readonly Font Section = new Font("Segoe UI", 12f, FontStyle.Bold);
        public static readonly Font Body = new Font("Segoe UI", 10f);
        public static readonly Font BodyBold = new Font("Segoe UI", 10f, FontStyle.Bold);
        public static readonly Font Small = new Font("Segoe UI", 9f);
        public static readonly Font SmallBold = new Font("Segoe UI", 9f, FontStyle.Bold);
        public static readonly Font Stat = new Font("Segoe UI", 25f, FontStyle.Regular);
        public static readonly Font Input = new Font("Segoe UI", 11f);

        public static Color Darken(Color c, int amount) => Color.FromArgb(c.A,
            Math.Max(0, c.R - amount), Math.Max(0, c.G - amount), Math.Max(0, c.B - amount));

        public static Label TextLabel(string text, Font font, Color? color = null) => new Label
        {
            Text = text, Font = font, ForeColor = color ?? TextDark,
            AutoSize = false, BackColor = Color.Transparent,
            Margin = Padding.Empty, UseMnemonic = false, AutoEllipsis = true
        };

        public static Button CreateButton(string text, Color back, int width = 150, int height = 40)
            => new SoftButton
            {
                Text = text, Size = new Size(width, height), BackColor = back,
                ForeColor = Color.White, Font = BodyBold, Cursor = Cursors.Hand,
                Margin = new Padding(0, 0, 12, 0), UseVisualStyleBackColor = false
            };

        public static Button SecondaryButton(string text, int width = 120)
        {
            var button = CreateButton(text, Raised, width);
            button.ForeColor = TextDark;
            return button;
        }

        public static Panel CreateCard() => new SoftPanel
        {
            BackColor = Raised, Radius = 18, Margin = Padding.Empty
        };

        // Borderless textbox inside a drawn container. The outline also shows keyboard focus.
        public static Panel TextField(TextBox input, int width, int height = 44)
        {
            input.Font = Input;
            int verticalPadding = input.Multiline ? 10 : Math.Max(4, (height - 26) / 2);
            var host = new SoftPanel
            {
                BackColor = Surface, Radius = 8, Outline = Border,
                Size = new Size(width, height), Padding = new Padding(12, verticalPadding, 12, verticalPadding)
            };
            input.BorderStyle = BorderStyle.None;
            input.BackColor = Surface;
            input.ForeColor = TextDark;
            input.Font = Input;
            input.Dock = DockStyle.Fill;
            host.Controls.Add(input);
            input.Enter += (_, _) => { host.Outline = Primary; host.Invalidate(); };
            input.Leave += (_, _) => { host.Outline = Border; host.Invalidate(); };
            return host;
        }

        public static Panel CreateStatCard(string caption, Color accent, out Label valueLabel)
        {
            var card = new Panel { Dock = DockStyle.Fill, BackColor = Raised, Margin = Padding.Empty };
            var title = TextLabel(caption, Small, TextMuted);
            title.SetBounds(20, 16, 160, 22);
            title.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            valueLabel = TextLabel("0", Stat, accent);
            valueLabel.SetBounds(18, 40, 160, 46);
            valueLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            card.Controls.AddRange(new Control[] { title, valueLabel });
            return card;
        }

        public static TableLayoutPanel StatStrip(params Panel[] cards)
        {
            var strip = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, ColumnCount = cards.Length, RowCount = 1,
                BackColor = Raised, Margin = Padding.Empty, Padding = Padding.Empty
            };
            strip.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            for (int i = 0; i < cards.Length; i++)
            {
                strip.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / cards.Length));
                strip.Controls.Add(cards[i], i, 0);
            }
            return strip;
        }

        // A single real destination per role: no decorative/dead navigation items.
        public static TableLayoutPanel Workspace(Form form, string title, string subtitle,
            string section, out Label subtitleLabel)
        {
            form.AutoScaleMode = AutoScaleMode.Font;
            form.Font = Body;
            form.BackColor = Background;
            form.StartPosition = FormStartPosition.CenterScreen;
            form.Padding = new Padding(16);
            var shell = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1,
                Margin = Padding.Empty, Padding = Padding.Empty
            };
            shell.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 182));
            shell.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            shell.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            var side = new Panel { Dock = DockStyle.Fill, Margin = new Padding(0, 0, 16, 0) };
            var mark = new BrandMark { Location = new Point(8, 20), Size = new Size(30, 30) };
            var brand = TextLabel("Paid Leave", Section);
            brand.SetBounds(44, 20, 124, 30);
            var descriptor = TextLabel("A little room to recharge.", Small, TextMuted);
            descriptor.SetBounds(8, 64, 150, 44);
            var active = new SoftPanel
            {
                BackColor = Color.FromArgb(220, 227, 219), Radius = 8,
                Location = new Point(0, 130), Size = new Size(162, 44)
            };
            var nav = TextLabel(section, BodyBold);
            nav.Dock = DockStyle.Fill;
            nav.Padding = new Padding(12, 0, 0, 0);
            nav.TextAlign = ContentAlignment.MiddleLeft;
            active.Controls.Add(nav);

            var account = new Panel { Dock = DockStyle.Bottom, Height = 132 };
            var user = TextLabel(Database.CurrentUser?.Username ?? "Account", BodyBold);
            user.SetBounds(8, 4, 148, 24);
            var role = TextLabel(Database.CurrentUser?.UserRole == Role.CEO
                ? "Company administrator" : "Employee account", Small, TextMuted);
            role.SetBounds(8, 30, 148, 24);
            var logout = SecondaryButton("Sign out", 156);
            logout.SetBounds(0, 72, 156, 40);
            logout.BackColor = Color.FromArgb(220, 227, 219);
            logout.Click += (_, _) => form.DialogResult = DialogResult.Retry;
            account.Controls.AddRange(new Control[] { user, role, logout });
            side.Controls.AddRange(new Control[] { mark, brand, descriptor, active, account });

            var sheet = new SoftPanel
            {
                Dock = DockStyle.Fill, BackColor = Surface, Radius = 22,
                Padding = new Padding(24), Margin = Padding.Empty
            };
            var page = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2,
                Margin = Padding.Empty, Padding = Padding.Empty, BackColor = Surface
            };
            page.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            page.RowStyles.Add(new RowStyle(SizeType.Absolute, 96));
            page.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            var header = new Panel { Dock = DockStyle.Fill, Margin = Padding.Empty, Size = new Size(600, 96) };
            var heading = TextLabel(title, Title);
            heading.SetBounds(0, 0, 600, 46);
            heading.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            subtitleLabel = TextLabel(subtitle, Body, TextMuted);
            subtitleLabel.SetBounds(2, 50, 598, 30);
            subtitleLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            header.Controls.AddRange(new Control[] { heading, subtitleLabel });
            var content = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 1,
                Margin = Padding.Empty, Padding = Padding.Empty, BackColor = Surface
            };
            page.Controls.Add(header, 0, 0);
            page.Controls.Add(content, 0, 1);
            sheet.Controls.Add(page);
            shell.Controls.Add(side, 0, 0);
            shell.Controls.Add(sheet, 1, 0);
            form.Controls.Add(shell);
            return content;
        }

        public static ComboBox StatusFilter()
        {
            var filter = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList, Font = Body,
                Width = 154, AccessibleName = "Filter by request status"
            };
            filter.Items.AddRange(new object[] { "All requests", "Pending", "Approved", "Rejected" });
            filter.SelectedIndex = 0;
            return filter;
        }

        public static bool MatchesStatus(LeaveRequest request, int index)
            => index <= 0 || request.Status == (RequestStatus)(index - 1);

        public static Panel GridHost(DataGridView grid, Label empty)
        {
            var holder = new Panel
            {
                Dock = DockStyle.Fill, BackColor = Surface,
                Margin = Padding.Empty, Padding = Padding.Empty
            };
            grid.Dock = DockStyle.Fill;
            empty.Dock = DockStyle.Fill;
            empty.TextAlign = ContentAlignment.MiddleCenter;
            empty.BackColor = Surface;
            holder.Controls.Add(grid);
            holder.Controls.Add(empty);
            return holder;
        }

        public static void StyleGrid(DataGridView grid)
        {
            grid.BorderStyle = BorderStyle.None;
            grid.BackgroundColor = Surface;
            grid.GridColor = Color.FromArgb(239, 242, 237);
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.RowHeadersVisible = false;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false;
            grid.ReadOnly = true;
            grid.MultiSelect = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.ColumnHeadersHeight = 40;
            grid.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Surface, ForeColor = TextMuted, Font = Small,
                Padding = new Padding(8, 0, 8, 0), SelectionBackColor = Surface,
                SelectionForeColor = TextMuted
            };
            grid.RowTemplate.Height = 52;
            grid.DefaultCellStyle = new DataGridViewCellStyle
            {
                Font = Body, ForeColor = TextDark, BackColor = Surface,
                Padding = new Padding(8, 0, 8, 0), SelectionBackColor = PrimarySoft,
                SelectionForeColor = TextDark
            };
            grid.AlternatingRowsDefaultCellStyle.BackColor = Surface;
            grid.DataBindingComplete += (_, _) => PrettifyColumns(grid);
            grid.CellFormatting += (_, e) =>
            {
                if (e.ColumnIndex < 0 || grid.Columns[e.ColumnIndex].DataPropertyName != "Status"
                    || e.Value is not RequestStatus status || e.CellStyle == null) return;
                var color = status == RequestStatus.Approved ? Success
                    : status == RequestStatus.Rejected ? Danger : Warning;
                e.CellStyle.ForeColor = color;
                e.CellStyle.SelectionForeColor = color;
                e.Value = status.ToString();
                e.FormattingApplied = true;
            };
        }

        private static void PrettifyColumns(DataGridView grid)
        {
            void Column(string name, string title, float weight, int minimum)
            {
                if (grid.Columns[name] is not DataGridViewColumn column) return;
                column.HeaderText = title;
                column.MinimumWidth = minimum;
                column.FillWeight = weight;
                column.SortMode = DataGridViewColumnSortMode.NotSortable;
            }
            Column("Id", "No.", 30, 48);
            Column("EmployeeName", "Employee", 100, 110);
            Column("StartDate", "From", 85, 100);
            Column("EndDate", "Until", 85, 100);
            Column("Reason", "Reason", 150, 120);
            Column("Status", "Decision", 85, 100);
            foreach (string name in new[] { "StartDate", "EndDate" })
                if (grid.Columns[name] is DataGridViewColumn column)
                {
                    column.DefaultCellStyle.Format = "dd MMM yyyy";
                    column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    column.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
            if (grid.Columns["Id"] is DataGridViewColumn id)
            {
                id.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                id.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
            grid.ClearSelection();
        }
    }

    // Rounded native surfaces, drawn without images or third-party dependencies.
    internal class SoftPanel : Panel
    {
        [DefaultValue(18)]
        public int Radius { get; set; } = 18;
        [DefaultValue(typeof(Color), "Transparent")]
        public Color Outline { get; set; } = Color.Transparent;

        public SoftPanel()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint
                | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        }

        internal static GraphicsPath Shape(RectangleF bounds, float radius)
        {
            var path = new GraphicsPath();
            float d = Math.Min(radius * 2, Math.Min(bounds.Width, bounds.Height));
            if (d <= 0) { path.AddRectangle(bounds); return path; }
            path.AddArc(bounds.Left, bounds.Top, d, d, 180, 90);
            path.AddArc(bounds.Right - d, bounds.Top, d, d, 270, 90);
            path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
            path.AddArc(bounds.Left, bounds.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            e.Graphics.Clear(Parent?.BackColor ?? Theme.Background);
            if (Width < 2 || Height < 2) return;
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using var path = Shape(new RectangleF(.5f, .5f, Width - 1, Height - 1), Radius);
            using var brush = new SolidBrush(BackColor);
            e.Graphics.FillPath(brush, path);
            if (Outline.A != 0)
            {
                using var pen = new Pen(Outline);
                e.Graphics.DrawPath(pen, path);
            }
        }
    }

    internal sealed class SoftButton : Button
    {
        private bool hovered;
        private bool pressed;
        public SoftButton()
        {
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint
                | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        }
        protected override void OnMouseEnter(EventArgs e) { hovered = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { hovered = false; pressed = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e) { pressed = true; Invalidate(); base.OnMouseDown(e); }
        protected override void OnMouseUp(MouseEventArgs e) { pressed = false; Invalidate(); base.OnMouseUp(e); }
        protected override void OnGotFocus(EventArgs e) { Invalidate(); base.OnGotFocus(e); }
        protected override void OnLostFocus(EventArgs e) { Invalidate(); base.OnLostFocus(e); }
        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.Clear(Parent?.BackColor ?? Theme.Surface);
            if (Width < 2 || Height < 2) return;
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            Color fill = !Enabled ? Theme.Border : pressed ? Theme.Darken(BackColor, 20)
                : hovered ? Theme.Darken(BackColor, 10) : BackColor;
            using var path = SoftPanel.Shape(new RectangleF(1, 1, Width - 2, Height - 2), 8);
            using var brush = new SolidBrush(fill);
            e.Graphics.FillPath(brush, path);
            if (Focused && ShowFocusCues)
            {
                using var pen = new Pen(Theme.Primary, 2);
                e.Graphics.DrawPath(pen, path);
            }
            TextRenderer.DrawText(e.Graphics, Text, Font, ClientRectangle,
                Enabled ? ForeColor : Theme.TextMuted,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }
    }

    internal sealed class BrandMark : Control
    {
        public BrandMark() { DoubleBuffered = true; }
        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            float scale = Math.Min(Width, Height) / 32f;
            e.Graphics.ScaleTransform(scale, scale);
            using var pen = new Pen(Theme.Primary, 2);
            using var path = SoftPanel.Shape(new RectangleF(3, 6, 26, 23), 5);
            e.Graphics.DrawPath(pen, path);
            e.Graphics.DrawLine(pen, 3, 13, 29, 13);
            e.Graphics.DrawLine(pen, 10, 3, 10, 9);
            e.Graphics.DrawLine(pen, 22, 3, 22, 9);
            e.Graphics.DrawLines(pen, new[] { new PointF(10, 21), new PointF(14, 25), new PointF(22, 17) });
        }
    }
}
