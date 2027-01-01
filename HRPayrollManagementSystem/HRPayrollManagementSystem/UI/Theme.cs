using System.Drawing.Drawing2D;

namespace HRPayrollManagementSystem.UI
{
    internal static class Theme
    {
        public static readonly Color Primary = Color.FromArgb(37, 99, 235);       // #2563EB
        public static readonly Color PrimaryDark = Color.FromArgb(29, 78, 216);   // #1D4ED8
        public static readonly Color SidebarBg = Color.FromArgb(15, 23, 42);      // #0F172A
        public static readonly Color SidebarItemBg = Color.FromArgb(30, 41, 59);  // #1E293B
        public static readonly Color Background = Color.FromArgb(203, 213, 225);  // #CBD5E1 (rich cool slate)
        public static readonly Color SurfaceBg = Color.FromArgb(241, 245, 249);   // #F1F5F9 (soft card surface)
        public static readonly Color CardBg = Color.FromArgb(248, 250, 252);      // #F8FAFC (inner group/card)
        public static readonly Color Border = Color.FromArgb(148, 163, 184);      // #94A3B8
        public static readonly Color TextPrimary = Color.FromArgb(15, 23, 42);    // #0F172A
        public static readonly Color TextMuted = Color.FromArgb(51, 65, 85);      // #334155
        public static readonly Color Success = Color.FromArgb(22, 163, 74);       // #16A34A
        public static readonly Color Danger = Color.FromArgb(220, 38, 38);        // #DC2626
        public static readonly Color Warning = Color.FromArgb(217, 119, 6);       // #D97706
        public static readonly Color Secondary = Color.FromArgb(71, 85, 105);     // #475569

        public static readonly Font BaseFont = new Font("Segoe UI", 9.5f, FontStyle.Regular);
        public static readonly Font BoldFont = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        public static readonly Font HeaderFont = new Font("Segoe UI", 13f, FontStyle.Bold);

        public static void Apply(Form form, bool isDashboard = false)
        {
            form.BackColor = Background;
            form.Font = BaseFont;
            form.ForeColor = TextPrimary;

            bool isLogin = form is LoginForm;
            if (!isLogin)
            {
                CenterContent(form, isDashboard);
                form.WindowState = FormWindowState.Maximized;
            }
            else
            {
                form.StartPosition = FormStartPosition.CenterScreen;
            }

            ApplyToControls(form.Controls, isDashboard);
        }

        private static void CenterContent(Form form, bool isDashboard)
        {
            if (form is EmployeePortalForm)
                return;

            foreach (Control c in form.Controls)
            {
                if (c.Name == "pnlOuterScroll")
                    return;
            }

            Panel? sidebar = null;
            List<Control> contentControls = new();

            foreach (Control c in form.Controls)
            {
                if (isDashboard && c is Panel p && p.Dock == DockStyle.Left)
                    sidebar = p;
                else
                    contentControls.Add(c);
            }

            int sidebarWidth = sidebar?.Width ?? 0;
            Size designSize = new(
                Math.Max(600, form.ClientSize.Width - sidebarWidth),
                Math.Max(450, form.ClientSize.Height));

            Panel cardHost = new()
            {
                Name = "pnlCenteredHost",
                Size = designSize,
                BackColor = SurfaceBg,
                Padding = new Padding(8)
            };

            form.Controls.Clear();
            foreach (Control c in contentControls)
            {
                if (sidebar != null)
                {
                    c.Location = new Point(c.Location.X - sidebarWidth, c.Location.Y);
                }
                cardHost.Controls.Add(c);
            }

            Panel outerScroll = new()
            {
                Name = "pnlOuterScroll",
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = Background
            };
            outerScroll.Controls.Add(cardHost);

            // Add Fill control first, then Left-docked sidebar so WinForms docks Left + Fill properly
            form.Controls.Add(outerScroll);
            if (sidebar != null)
                form.Controls.Add(sidebar);

            void Reposition()
            {
                int x = Math.Max(20, (outerScroll.ClientSize.Width - cardHost.Width) / 2);
                int y = Math.Max(20, (outerScroll.ClientSize.Height - cardHost.Height) / 2);
                cardHost.Location = new Point(x, y);
            }

            outerScroll.Resize += (_, _) => Reposition();
            form.Shown += (_, _) => Reposition();
            Reposition();
        }

        private static void ApplyToControls(Control.ControlCollection controls, bool isDashboard)
        {
            foreach (Control ctrl in controls)
            {
                switch (ctrl)
                {
                    case DataGridView dgv:
                        StyleGrid(dgv);
                        ApplyRoundedCorners(dgv, 10);
                        break;

                    case Button btn:
                        StyleButton(btn, isDashboard);
                        if (!(isDashboard && btn.Parent is Panel p && p.Dock == DockStyle.Left))
                            ApplyRoundedCorners(btn, 8);
                        break;

                    case GroupBox grp:
                        grp.BackColor = CardBg;
                        grp.ForeColor = TextPrimary;
                        grp.Font = BoldFont;
                        ApplyRoundedCorners(grp, 12);
                        break;

                    case TextBox txt:
                        // Do not clip TextBox Region so Win32 FixedSingle border stays crisp and unbroken
                        txt.BorderStyle = BorderStyle.FixedSingle;
                        txt.BackColor = txt.ReadOnly ? Color.FromArgb(226, 232, 240) : Color.White;
                        txt.ForeColor = TextPrimary;
                        txt.Font = BaseFont;
                        break;

                    case ComboBox cmb:
                        cmb.FlatStyle = FlatStyle.Standard;
                        cmb.BackColor = Color.White;
                        cmb.ForeColor = TextPrimary;
                        cmb.Font = BaseFont;
                        break;

                    case RichTextBox rtb:
                        rtb.BorderStyle = BorderStyle.FixedSingle;
                        rtb.BackColor = Color.White;
                        rtb.ForeColor = TextPrimary;
                        rtb.Font = BaseFont;
                        break;

                    case Label lbl:
                        if (lbl.Parent is Panel parentPnl && (parentPnl.Dock == DockStyle.Left || parentPnl.BackColor.GetBrightness() < 0.45f))
                            lbl.ForeColor = Color.White;
                        else if (lbl.ForeColor == Color.Empty || lbl.ForeColor == SystemColors.ControlText || lbl.ForeColor.GetBrightness() > 0.65f)
                            lbl.ForeColor = TextPrimary;
                        break;

                    case CheckBox chk:
                        chk.ForeColor = TextPrimary;
                        chk.Font = BaseFont;
                        break;

                    case Panel pnl:
                        if (isDashboard && pnl.Dock == DockStyle.Left)
                        {
                            pnl.BackColor = SidebarBg;
                        }
                        else if (pnl.Name == "pnlLeft")
                        {
                            pnl.BackColor = SidebarBg;
                            ApplyRoundedCorners(pnl, 12);
                        }
                        else if (pnl.Name == "pnlCenteredHost")
                        {
                            pnl.BackColor = SurfaceBg;
                            ApplyRoundedCorners(pnl, 16);
                        }
                        else if (pnl.BackColor == Color.White || pnl.BackColor == SystemColors.Control)
                        {
                            if (pnl.Name != "pnlOuterScroll" && pnl.Dock != DockStyle.Fill && pnl.Dock != DockStyle.Top)
                            {
                                pnl.BackColor = CardBg;
                                ApplyRoundedCorners(pnl, 12);
                            }
                        }
                        break;
                }

                if (ctrl.HasChildren)
                {
                    ApplyToControls(ctrl.Controls, isDashboard);
                }
            }
        }

        public static void ApplyRoundedCorners(Control ctrl, int radius)
        {
            if (ctrl.Width <= 0 || ctrl.Height <= 0)
                return;

            void UpdateRegion()
            {
                if (ctrl.Width <= radius * 2 || ctrl.Height <= radius * 2)
                    return;

                using GraphicsPath path = CreateRoundedPath(new Rectangle(0, 0, ctrl.Width, ctrl.Height), radius);
                ctrl.Region?.Dispose();
                ctrl.Region = new Region(path);
            }

            UpdateRegion();
            ctrl.SizeChanged += (_, _) => UpdateRegion();
        }

        private static GraphicsPath CreateRoundedPath(Rectangle rect, int radius)
        {
            GraphicsPath path = new();
            int d = radius * 2;
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        public static void StyleGrid(DataGridView dgv)
        {
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.GridColor = Color.FromArgb(203, 213, 225);
            dgv.EnableHeadersVisualStyles = false;
            dgv.RowHeadersVisible = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.RowTemplate.Height = 34;

            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv.ColumnHeadersHeight = 38;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = SidebarItemBg;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = BoldFont;

            dgv.DefaultCellStyle.BackColor = Color.White;
            dgv.DefaultCellStyle.ForeColor = TextPrimary;
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(191, 219, 254);
            dgv.DefaultCellStyle.SelectionForeColor = TextPrimary;
            dgv.DefaultCellStyle.Padding = new Padding(6, 2, 6, 2);

            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(241, 245, 249);
        }

        public static void StyleButton(Button btn, bool isDashboard = false)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Cursor = Cursors.Hand;
            btn.Font = BoldFont;

            if (isDashboard && btn.Parent is Panel pnl && pnl.Dock == DockStyle.Left)
            {
                btn.BackColor = SidebarBg;
                btn.ForeColor = Color.White;
                btn.FlatAppearance.MouseOverBackColor = SidebarItemBg;
                btn.TextAlign = ContentAlignment.MiddleLeft;
                btn.ImageAlign = ContentAlignment.MiddleLeft;
                btn.TextImageRelation = TextImageRelation.ImageBeforeText;
                btn.Padding = new Padding(12, 0, 8, 0);
                btn.Image = CreateSidebarIcon(btn.Name, Color.FromArgb(191, 219, 254));
                return;
            }

            string name = (btn.Name + " " + btn.Text).ToLowerInvariant();
            if (name.Contains("delete") || name.Contains("reject") || name.Contains("logout") || name.Contains("settings"))
            {
                btn.BackColor = Danger;
                btn.ForeColor = Color.White;
                btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(185, 28, 28);
            }
            else if (name.Contains("save") || name.Contains("approve") || name.Contains("add") || name.Contains("submit") || name.Contains("calculate"))
            {
                btn.BackColor = Success;
                btn.ForeColor = Color.White;
                btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(21, 128, 61);
            }
            else if (name.Contains("clear") || name.Contains("cancel") || name.Contains("reset"))
            {
                btn.BackColor = Secondary;
                btn.ForeColor = Color.White;
                btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(51, 65, 85);
            }
            else
            {
                btn.BackColor = Primary;
                btn.ForeColor = Color.White;
                btn.FlatAppearance.MouseOverBackColor = PrimaryDark;
            }
        }

        private static Bitmap CreateSidebarIcon(string buttonName, Color color)
        {
            string glyph = buttonName switch
            {
                "btnDashboard" => "\uE80F",             // Home
                "btnEmployeeRegistration" => "\uE77B",  // Contact / Add User
                "btnEmployeeDirectory" => "\uE716",     // People
                "btnAttendanceMgt" => "\uE787",         // Calendar
                "btnLeaveApplication" => "\uE8A5",      // Document
                "btnLeaveApproval" => "\uE73E",         // CheckMark
                "btnDepartments" => "\uE821",           // Work / Building
                "btnPayrollProcessing" => "\uE8C7",     // Payment / Card
                "btnReportsViewer" => "\uE9D2",         // BarChart / Report
                "btnLogout" => "\uF3B1",                // SignOut
                _ => "\uE8A5"
            };

            Bitmap bmp = new Bitmap(20, 20);
            using Graphics g = Graphics.FromImage(bmp);
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
            using Font iconFont = new Font("Segoe MDL2 Assets", 12f, FontStyle.Regular, GraphicsUnit.Point);
            using SolidBrush brush = new SolidBrush(color);
            using StringFormat sf = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            };
            g.DrawString(glyph, iconFont, brush, new RectangleF(0, 0, 20, 20), sf);
            return bmp;
        }
    }
}
