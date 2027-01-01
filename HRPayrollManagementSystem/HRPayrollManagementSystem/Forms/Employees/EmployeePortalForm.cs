using HRPayrollManagementSystem.Data;
using HRPayrollManagementSystem.Session;
using HRPayrollManagementSystem.UI;
using MySql.Data.MySqlClient;
using System.Data;

namespace HRPayrollManagementSystem
{
    public class EmployeePortalForm : Form
    {
        private readonly int _employeeId;
        private readonly Label _lblHeaderTitle = new();
        private readonly Label _lblHeaderSub = new();
        private readonly Label _lblAnnual = new();
        private readonly Label _lblCasual = new();
        private readonly Label _lblMedical = new();
        private readonly DataGridView _dgvLeaveHistory = new();
        private readonly DataGridView _dgvAttendance = new();
        private readonly DataGridView _dgvPayslips = new();

        public EmployeePortalForm(int employeeId)
        {
            _employeeId = employeeId;
            InitializePortalUI();
            Load += EmployeePortalForm_Load;
        }

        private void InitializePortalUI()
        {
            Text = "Employee Self-Service Portal";
            Size = new Size(1050, 680);
            MinimumSize = new Size(900, 580);

            // Top Header
            Panel header = new()
            {
                Dock = DockStyle.Top,
                Height = 76,
                BackColor = Theme.SidebarBg,
                Padding = new Padding(24, 14, 24, 14)
            };

            _lblHeaderTitle.AutoSize = true;
            _lblHeaderTitle.ForeColor = Color.White;
            _lblHeaderTitle.Font = new Font("Segoe UI", 14f, FontStyle.Bold);
            _lblHeaderTitle.Location = new Point(24, 12);
            _lblHeaderTitle.Text = "Welcome";

            _lblHeaderSub.AutoSize = true;
            _lblHeaderSub.ForeColor = Color.FromArgb(148, 163, 184);
            _lblHeaderSub.Font = new Font("Segoe UI", 9.5f);
            _lblHeaderSub.Location = new Point(24, 42);
            _lblHeaderSub.Text = "Employee Self-Service";

            Button btnLogout = new()
            {
                Name = "btnLogout",
                Text = "Logout",
                Size = new Size(100, 36),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Location = new Point(header.Width - 124, 20)
            };
            btnLogout.Click += (_, _) =>
            {
                UserSession.Clear();
                LoginForm login = new();
                login.Show();
                Close();
            };

            header.Controls.Add(_lblHeaderTitle);
            header.Controls.Add(_lblHeaderSub);
            header.Controls.Add(btnLogout);

            // Main Tabs
            TabControl tabs = new()
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10f, FontStyle.Regular),
                Padding = new Point(14, 8)
            };

            TabPage tabLeave = new("My Leave") { BackColor = Theme.Background, Padding = new Padding(16) };
            TabPage tabAttendance = new("My Attendance") { BackColor = Theme.Background, Padding = new Padding(16) };
            TabPage tabPayslips = new("My Payslips") { BackColor = Theme.Background, Padding = new Padding(16) };

            BuildLeaveTab(tabLeave);
            BuildAttendanceTab(tabAttendance);
            BuildPayslipsTab(tabPayslips);

            tabs.TabPages.AddRange(new[] { tabLeave, tabAttendance, tabPayslips });

            Controls.Add(tabs);
            Controls.Add(header);
        }

        private void BuildLeaveTab(TabPage tab)
        {
            Panel topBar = new() { Dock = DockStyle.Top, Height = 92, BackColor = Theme.Background };

            Panel cardAnnual = CreateBalanceCard("Annual Leave", _lblAnnual, Theme.Primary, 0);
            Panel cardCasual = CreateBalanceCard("Casual Leave", _lblCasual, Theme.Warning, 210);
            Panel cardMedical = CreateBalanceCard("Medical Leave", _lblMedical, Theme.Success, 420);

            Button btnApplyLeave = new()
            {
                Name = "btnAddLeave",
                Text = "+ Apply for Leave",
                Size = new Size(170, 42),
                Location = new Point(640, 18)
            };
            btnApplyLeave.Click += (_, _) =>
            {
                using LeaveApplicationForm form = new(_employeeId);
                form.ShowDialog(this);
                LoadLeaveData();
            };

            topBar.Controls.AddRange(new Control[] { cardAnnual, cardCasual, cardMedical, btnApplyLeave });

            _dgvLeaveHistory.Dock = DockStyle.Fill;
            _dgvLeaveHistory.ReadOnly = true;
            _dgvLeaveHistory.AllowUserToAddRows = false;

            tab.Controls.Add(_dgvLeaveHistory);
            tab.Controls.Add(topBar);
        }

        private void BuildAttendanceTab(TabPage tab)
        {
            _dgvAttendance.Dock = DockStyle.Fill;
            _dgvAttendance.ReadOnly = true;
            _dgvAttendance.AllowUserToAddRows = false;
            tab.Controls.Add(_dgvAttendance);
        }

        private void BuildPayslipsTab(TabPage tab)
        {
            Panel actions = new() { Dock = DockStyle.Top, Height = 52, BackColor = Theme.Background };
            Button btnPreview = new()
            {
                Name = "btnLoadPayslip",
                Text = "View Selected Payslip",
                Size = new Size(180, 36),
                Location = new Point(0, 6)
            };
            btnPreview.Click += BtnPreviewPayslip_Click;
            actions.Controls.Add(btnPreview);

            _dgvPayslips.Dock = DockStyle.Fill;
            _dgvPayslips.ReadOnly = true;
            _dgvPayslips.AllowUserToAddRows = false;

            tab.Controls.Add(_dgvPayslips);
            tab.Controls.Add(actions);
        }

        private static Panel CreateBalanceCard(string title, Label valueLabel, Color accent, int left)
        {
            Panel card = new()
            {
                Size = new Size(195, 76),
                Location = new Point(left, 4),
                BackColor = Theme.CardBg
            };

            Panel stripe = new() { Dock = DockStyle.Left, Width = 5, BackColor = accent };
            Label lblTitle = new()
            {
                Text = title,
                ForeColor = Theme.TextMuted,
                Font = new Font("Segoe UI", 9f),
                Location = new Point(14, 10),
                AutoSize = true
            };

            valueLabel.Text = "0 days";
            valueLabel.ForeColor = Theme.TextPrimary;
            valueLabel.Font = new Font("Segoe UI", 14f, FontStyle.Bold);
            valueLabel.Location = new Point(14, 34);
            valueLabel.AutoSize = true;

            card.Controls.Add(lblTitle);
            card.Controls.Add(valueLabel);
            card.Controls.Add(stripe);
            return card;
        }

        private void EmployeePortalForm_Load(object? sender, EventArgs e)
        {
            Theme.Apply(this);
            LoadProfile();
            LoadLeaveData();
            LoadAttendanceData();
            LoadPayslipsData();
        }

        private void LoadProfile()
        {
            try
            {
                using MySqlConnection conn = DatabaseConfig.CreateConnection();
                conn.Open();
                const string query = @"SELECT e.FullName, e.EmployeeCode, d.DepartmentName, des.DesignationName
                                       FROM Employees e
                                       JOIN Departments d ON e.DepartmentID = d.DepartmentID
                                       JOIN Designations des ON e.DesignationID = des.DesignationID
                                       WHERE e.EmployeeID = @id";
                using MySqlCommand cmd = new(query, conn);
                cmd.Parameters.AddWithValue("@id", _employeeId);
                using MySqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    string code = dr["EmployeeCode"]?.ToString() ?? $"EMP-{_employeeId:D4}";
                    _lblHeaderTitle.Text = $"{dr["FullName"]} ({code})";
                    _lblHeaderSub.Text = $"{dr["DesignationName"]} • {dr["DepartmentName"]}";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading profile: " + ex.Message);
            }
        }

        private void LoadLeaveData()
        {
            try
            {
                using MySqlConnection conn = DatabaseConfig.CreateConnection();
                conn.Open();

                using (MySqlCommand balCmd = new("SELECT AnnualLeave, CasualLeave, MedicalLeave FROM LeaveBalances WHERE EmployeeID = @id", conn))
                {
                    balCmd.Parameters.AddWithValue("@id", _employeeId);
                    using MySqlDataReader dr = balCmd.ExecuteReader();
                    if (dr.Read())
                    {
                        _lblAnnual.Text = $"{dr["AnnualLeave"]} days";
                        _lblCasual.Text = $"{dr["CasualLeave"]} days";
                        _lblMedical.Text = $"{dr["MedicalLeave"]} days";
                    }
                }

                const string reqQuery = @"SELECT LeaveID, LeaveType, FromDate, ToDate, NumberOfDays, Status, ApprovalDate, Comments
                                          FROM LeaveRequests
                                          WHERE EmployeeID = @id
                                          ORDER BY LeaveID DESC";
                using MySqlCommand reqCmd = new(reqQuery, conn);
                reqCmd.Parameters.AddWithValue("@id", _employeeId);
                MySqlDataAdapter da = new(reqCmd);
                DataTable dt = new();
                da.Fill(dt);
                _dgvLeaveHistory.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading leave data: " + ex.Message);
            }
        }

        private void LoadAttendanceData()
        {
            try
            {
                using MySqlConnection conn = DatabaseConfig.CreateConnection();
                conn.Open();
                const string query = @"SELECT AttendanceDate, CheckIn, CheckOut, TotalHours, Status, Remarks
                                       FROM Attendance
                                       WHERE EmployeeID = @id
                                       ORDER BY AttendanceDate DESC
                                       LIMIT 60";
                using MySqlCommand cmd = new(query, conn);
                cmd.Parameters.AddWithValue("@id", _employeeId);
                MySqlDataAdapter da = new(cmd);
                DataTable dt = new();
                da.Fill(dt);
                _dgvAttendance.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading attendance: " + ex.Message);
            }
        }

        private void LoadPayslipsData()
        {
            try
            {
                using MySqlConnection conn = DatabaseConfig.CreateConnection();
                conn.Open();
                const string query = @"SELECT PayrollMonth, PayrollYear, WorkingDays, PresentDays,
                                              BasicSalary, Allowance, OTAmount, EPF, OtherDeductions, NetSalary, PayrollStatus
                                       FROM Payroll
                                       WHERE EmployeeID = @id
                                       ORDER BY PayrollYear DESC, PayrollMonth DESC";
                using MySqlCommand cmd = new(query, conn);
                cmd.Parameters.AddWithValue("@id", _employeeId);
                MySqlDataAdapter da = new(cmd);
                DataTable dt = new();
                da.Fill(dt);
                _dgvPayslips.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading payslips: " + ex.Message);
            }
        }

        private void BtnPreviewPayslip_Click(object? sender, EventArgs e)
        {
            if (_dgvPayslips.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a payroll row to view the payslip.");
                return;
            }

            DataGridViewRow row = _dgvPayslips.SelectedRows[0];
            string slip =
                $"==========================================\n" +
                $"  PAYSLIP - {row.Cells["PayrollMonth"].Value}/{row.Cells["PayrollYear"].Value}\n" +
                $"==========================================\n" +
                $"Employee       : {_lblHeaderTitle.Text}\n" +
                $"Working / Pres : {row.Cells["WorkingDays"].Value} / {row.Cells["PresentDays"].Value} days\n" +
                $"------------------------------------------\n" +
                $"Basic Salary   : LKR {Convert.ToDecimal(row.Cells["BasicSalary"].Value ?? 0):N2}\n" +
                $"Allowance      : LKR {Convert.ToDecimal(row.Cells["Allowance"].Value ?? 0):N2}\n" +
                $"OT Amount      : LKR {Convert.ToDecimal(row.Cells["OTAmount"].Value ?? 0):N2}\n" +
                $"------------------------------------------\n" +
                $"EPF (8%)       : LKR -{Convert.ToDecimal(row.Cells["EPF"].Value ?? 0):N2}\n" +
                $"Other Deduct.  : LKR -{Convert.ToDecimal(row.Cells["OtherDeductions"].Value ?? 0):N2}\n" +
                $"------------------------------------------\n" +
                $"NET SALARY     : LKR {Convert.ToDecimal(row.Cells["NetSalary"].Value ?? 0):N2}\n" +
                $"Status         : {row.Cells["PayrollStatus"].Value}\n" +
                $"==========================================";

            MessageBox.Show(slip, "Payslip Preview", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
