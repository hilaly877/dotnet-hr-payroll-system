using HRPayrollManagementSystem.Data;
using HRPayrollManagementSystem.Security;
using HRPayrollManagementSystem.Session;
using HRPayrollManagementSystem.UI;
using MySql.Data.MySqlClient;

namespace HRPayrollManagementSystem
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            Theme.Apply(this);
            txtPassword.UseSystemPasswordChar = true;

            cmbRole.Items.Add("-- Select Role --");
            cmbRole.Items.Add("Admin");
            cmbRole.Items.Add("Employee");

            cmbRole.SelectedIndex = 0; 
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtUsername.Clear();
            txtPassword.Clear();
            cmbRole.SelectedIndex = 0;
            chkShowPassword.Checked = false;
            txtUsername.Focus();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();
            string role = cmbRole.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter both username and password.");
                return;
            }

            if (cmbRole.SelectedIndex == 0)
            {
                MessageBox.Show("Please select a role.");
                return;
            }

            try
            {
                using (MySqlConnection conn = DatabaseConfig.CreateConnection())
                {
                    conn.Open();
                    string query = "SELECT UserID, EmployeeID, PasswordHash FROM Users WHERE Username=@username AND Role=@role";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@username", username);
                    cmd.Parameters.AddWithValue("@role", role);

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string storedHash = reader["PasswordHash"]?.ToString() ?? string.Empty;
                            bool isValid = PasswordHasher.Verify(password, storedHash) || storedHash == password;
                            if (!isValid)
                            {
                                MessageBox.Show("Invalid username, password, or role.");
                                return;
                            }

                            int userId = Convert.ToInt32(reader["UserID"]);
                            int? empId = reader["EmployeeID"] == DBNull.Value ? null : Convert.ToInt32(reader["EmployeeID"]);
                            UserSession.Start(userId, empId, username, role);
                            reader.Close();

                            using (MySqlCommand loginUpdate = new MySqlCommand("UPDATE Users SET LastLoginAt = NOW() WHERE UserID = @uid", conn))
                            {
                                loginUpdate.Parameters.AddWithValue("@uid", userId);
                                loginUpdate.ExecuteNonQuery();
                            }
                            AuditLogger.Log("LOGIN", "Users", userId, $"User '{username}' logged in as {role}");

                            if (role == "Admin")
                            {
                                DashboardForm dashboard = new DashboardForm();
                                dashboard.FormClosed += (s, args) => {
                                    if (args.CloseReason == CloseReason.UserClosing)
                                        Application.Exit();
                                };
                                dashboard.Show();
                            }
                            else if (role == "Employee")
                            {
                                if (empId == null)
                                {
                                    MessageBox.Show("This user account is not linked to an employee profile.");
                                    return;
                                }

                                string leaveMsg = CheckLeaveStatus(empId.Value, conn);
                                if (!string.IsNullOrEmpty(leaveMsg))
                                {
                                    MessageBox.Show(leaveMsg, "Leave Status Notification", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                }

                                EmployeePortalForm portal = new EmployeePortalForm(empId.Value);
                                portal.FormClosed += (s, args) => {
                                    if (args.CloseReason == CloseReason.UserClosing)
                                        Application.Exit();
                                };
                                portal.Show();
                            }
                            
                            this.Hide();
                        }
                        else
                        {
                            MessageBox.Show("Invalid username, password, or role.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Login Error: " + ex.Message);
            }
        }

        private string CheckLeaveStatus(int empId, MySqlConnection conn)
        {
            string message = "";
            try
            {
                // Find if today is within an approved leave period
                string query = "SELECT LeaveType, Status FROM LeaveRequests WHERE EmployeeID = @id AND Status = 'Approved' AND CURDATE() BETWEEN FromDate AND ToDate LIMIT 1";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", empId);
                
                using (MySqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        message = "Note: You have an APPROVED " + dr["LeaveType"].ToString() + " leave starting from today or currently active.";
                    }
                }
            }
            catch { } // Silent fail for notification
            return message;
        }
    }
}
